using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using MuteFlow.Interop;

namespace MuteFlow
{
    public enum SpeakerState { Unavailable, Enabled, Disabled }

    public sealed class EndpointInfo
    {
        public string Id;
        public string Description;   // "Alto-falantes"
        public string Interface;     // "Realtek(R) Audio"
        public uint State;
        public uint FormFactor;
        public override string ToString()
        {
            return string.Format("{0} | {1} ({2}) | state=0x{3:X} | formFactor={4}", Id, Description, Interface, State, FormFactor);
        }
    }

    /// <summary>
    /// Finds the Realtek speaker endpoint, reads its state and switches it between
    /// enabled ("Permitir") and disabled ("Não permitir") without touching any other endpoint.
    /// </summary>
    public sealed class AudioController : IDisposable
    {
        public const uint DEVICE_STATE_ACTIVE = 0x1;
        public const uint DEVICE_STATE_DISABLED = 0x2;
        public const uint DEVICE_STATE_NOTPRESENT = 0x4;
        public const uint DEVICE_STATE_UNPLUGGED = 0x8;
        public const uint DEVICE_STATEMASK_ALL = 0xF;
        const uint FORMFACTOR_SPEAKERS = 1;

        static readonly PROPERTYKEY PKEY_Device_DeviceDesc = new PROPERTYKEY(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 2);
        static readonly PROPERTYKEY PKEY_DeviceInterface_FriendlyName = new PROPERTYKEY(new Guid("026e516e-b814-414b-83cd-856d6fef4822"), 2);
        static readonly PROPERTYKEY PKEY_AudioEndpoint_FormFactor = new PROPERTYKEY(new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"), 0);

        static readonly Guid CLSID_PolicyConfigClient = new Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9");
        static readonly Guid CLSID_PolicyConfigVistaClient = new Guid("294935CE-F637-4E7C-A41B-AB255460B862");

        IMMDeviceEnumerator enumerator;
        NotificationClient client;

        /// <summary>Raised on an arbitrary thread whenever any endpoint changes state or appears/disappears.</summary>
        public event Action Changed;

        public string DeviceId { get; private set; }
        public string DeviceName { get; private set; }

        public AudioController()
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            client = new NotificationClient(this);
            enumerator.RegisterEndpointNotificationCallback(client);
        }

        internal void RaiseChanged()
        {
            var h = Changed;
            if (h != null) h();
        }

        public List<EndpointInfo> ListRenderEndpoints()
        {
            var result = new List<EndpointInfo>();
            IMMDeviceCollection col;
            if (enumerator.EnumAudioEndpoints(EDataFlow.eRender, DEVICE_STATEMASK_ALL, out col) != 0 || col == null) return result;
            try
            {
                uint count;
                col.GetCount(out count);
                for (uint i = 0; i < count; i++)
                {
                    IMMDevice dev;
                    if (col.Item(i, out dev) != 0 || dev == null) continue;
                    try
                    {
                        var info = new EndpointInfo();
                        string id;
                        dev.GetId(out id);
                        info.Id = id;
                        uint st;
                        dev.GetState(out st);
                        info.State = st & DEVICE_STATEMASK_ALL;
                        IPropertyStore ps;
                        if (dev.OpenPropertyStore(0 /* STGM_READ */, out ps) == 0 && ps != null)
                        {
                            try
                            {
                                info.Description = ReadString(ps, PKEY_Device_DeviceDesc);
                                info.Interface = ReadString(ps, PKEY_DeviceInterface_FriendlyName);
                                info.FormFactor = ReadUInt(ps, PKEY_AudioEndpoint_FormFactor);
                            }
                            finally { Marshal.ReleaseComObject(ps); }
                        }
                        result.Add(info);
                    }
                    finally { Marshal.ReleaseComObject(dev); }
                }
            }
            finally { Marshal.ReleaseComObject(col); }
            return result;
        }

        public static bool IsRealtekSpeaker(EndpointInfo e)
        {
            if (e.State == DEVICE_STATE_NOTPRESENT) return false;
            if (e.Interface == null || e.Interface.IndexOf("Realtek", StringComparison.OrdinalIgnoreCase) < 0) return false;
            if (e.FormFactor == FORMFACTOR_SPEAKERS) return true;
            string d = e.Description ?? "";
            return d.IndexOf("Alto-falante", StringComparison.OrdinalIgnoreCase) >= 0
                || d.IndexOf("Speaker", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Locates the speaker endpoint. Returns true if the chosen device changed.</summary>
        public bool Resolve(string preferredId)
        {
            List<EndpointInfo> list;
            try { list = ListRenderEndpoints(); }
            catch (Exception ex) { Log.Error("Enumerating endpoints", ex); list = new List<EndpointInfo>(); }

            EndpointInfo pick = null;
            if (!string.IsNullOrEmpty(preferredId))
                pick = list.FirstOrDefault(e => string.Equals(e.Id, preferredId, StringComparison.OrdinalIgnoreCase) && IsRealtekSpeaker(e));
            if (pick == null)
                pick = list.Where(IsRealtekSpeaker)
                           .OrderBy(e => e.State == DEVICE_STATE_ACTIVE ? 0 : e.State == DEVICE_STATE_DISABLED ? 1 : 2)
                           .FirstOrDefault();

            string newId = pick == null ? null : pick.Id;
            bool changed = !string.Equals(newId, DeviceId, StringComparison.OrdinalIgnoreCase);
            DeviceId = newId;
            DeviceName = pick == null ? null : string.Format("{0} ({1})", pick.Description, pick.Interface);
            return changed;
        }

        public SpeakerState GetState()
        {
            string id = DeviceId;
            if (id == null) return SpeakerState.Unavailable;
            IMMDevice dev;
            if (enumerator.GetDevice(id, out dev) != 0 || dev == null) return SpeakerState.Unavailable;
            try
            {
                uint st;
                if (dev.GetState(out st) != 0) return SpeakerState.Unavailable;
                st &= DEVICE_STATEMASK_ALL;
                if (st == DEVICE_STATE_DISABLED) return SpeakerState.Disabled;
                if (st == DEVICE_STATE_ACTIVE || st == DEVICE_STATE_UNPLUGGED) return SpeakerState.Enabled;
                return SpeakerState.Unavailable;
            }
            finally { Marshal.ReleaseComObject(dev); }
        }

        /// <summary>Enables or disables one endpoint. Safe to call from a worker (MTA) thread.</summary>
        public static int SetEnabled(string deviceId, bool enabled)
        {
            if (string.IsNullOrEmpty(deviceId)) return unchecked((int)0x80070057); // E_INVALIDARG
            object o = null;
            try
            {
                o = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_PolicyConfigClient));
                var pc = o as IPolicyConfig;
                if (pc != null) return pc.SetEndpointVisibility(deviceId, enabled ? 1 : 0);
            }
            catch (Exception ex) { Log.Error("IPolicyConfig", ex); }
            finally { if (o != null) Marshal.ReleaseComObject(o); }

            o = null;
            try
            {
                o = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_PolicyConfigVistaClient));
                var pv = o as IPolicyConfigVista;
                if (pv != null) return pv.SetEndpointVisibility(deviceId, enabled ? 1 : 0);
            }
            catch (Exception ex) { Log.Error("IPolicyConfigVista", ex); }
            finally { if (o != null) Marshal.ReleaseComObject(o); }
            return unchecked((int)0x80004002); // E_NOINTERFACE
        }

        static string ReadString(IPropertyStore ps, PROPERTYKEY key)
        {
            PROPVARIANT pv;
            if (ps.GetValue(ref key, out pv) != 0) return null;
            try { return pv.vt == 31 /* VT_LPWSTR */ ? Marshal.PtrToStringUni(pv.pointerValue) : null; }
            finally { Native.PropVariantClear(ref pv); }
        }

        static uint ReadUInt(IPropertyStore ps, PROPERTYKEY key)
        {
            PROPVARIANT pv;
            if (ps.GetValue(ref key, out pv) != 0) return uint.MaxValue;
            try { return pv.vt == 19 /* VT_UI4 */ ? pv.uintValue : uint.MaxValue; }
            finally { Native.PropVariantClear(ref pv); }
        }

        public void Dispose()
        {
            if (enumerator != null)
            {
                try { if (client != null) enumerator.UnregisterEndpointNotificationCallback(client); } catch { }
                Marshal.ReleaseComObject(enumerator);
                enumerator = null;
            }
        }
    }

    [ComVisible(true)]
    public sealed class NotificationClient : IMMNotificationClient
    {
        readonly AudioController owner;
        internal NotificationClient(AudioController owner) { this.owner = owner; }

        void Raise() { try { owner.RaiseChanged(); } catch (Exception ex) { Log.Error("Notification", ex); } }

        public void OnDeviceStateChanged(string deviceId, uint newState) { Raise(); }
        public void OnDeviceAdded(string deviceId) { Raise(); }
        public void OnDeviceRemoved(string deviceId) { Raise(); }
        public void OnDefaultDeviceChanged(EDataFlow flow, ERole role, string deviceId) { }
        public void OnPropertyValueChanged(string deviceId, PROPERTYKEY key) { }
    }
}

namespace MuteFlow
{
    public enum DeviceKind { Speaker, Headphones, Other }

    public sealed class DeviceView
    {
        public string Id, Name, Sub;
        public DeviceKind Kind;
        public bool Enabled;     // effective (optimistic) state
        public bool Unplugged;   // jack/Bluetooth not connected right now
    }

    /// <summary>
    /// Single owner of the Core Audio state for the whole app. Everything visible (widgets, panel)
    /// reads from here and is refreshed by one notification, so all views always agree.
    /// A switch is shown immediately (optimistic) and confirmed or rolled back by the real state.
    /// </summary>
    public sealed class AudioHub : IDisposable
    {
        readonly AudioController ctl;
        readonly System.Windows.Threading.Dispatcher ui;
        readonly System.Windows.Threading.DispatcherTimer coalesce;
        Dictionary<string, EndpointInfo> map = new Dictionary<string, EndpointInfo>(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string, KeyValuePair<bool, DateTime>> pending = new Dictionary<string, KeyValuePair<bool, DateTime>>(StringComparer.OrdinalIgnoreCase);

        public event Action Updated;
        /// <summary>Raised when Windows refused a change: the ids that did not switch.</summary>
        public event Action<List<string>> Failed;

        public AudioHub()
        {
            ui = System.Windows.Threading.Dispatcher.CurrentDispatcher;
            ctl = new AudioController();
            coalesce = new System.Windows.Threading.DispatcherTimer(TimeSpan.FromMilliseconds(60), System.Windows.Threading.DispatcherPriority.Normal, delegate { coalesce.Stop(); Refresh(); }, ui);
            coalesce.Stop();
            ctl.Changed += () => ui.BeginInvoke(new Action(() => { coalesce.Stop(); coalesce.Start(); }));
            Refresh();
        }

        public void Refresh()
        {
            var next = new Dictionary<string, EndpointInfo>(StringComparer.OrdinalIgnoreCase);
            try { foreach (var e in ctl.ListRenderEndpoints()) next[e.Id] = e; }
            catch (Exception ex) { Log.Error("Enumerating endpoints", ex); return; }
            map = next;
            var now = DateTime.UtcNow;
            foreach (var id in pending.Keys.ToList())
            {
                bool? real = RealEnabled(id);
                if (real == null || real.Value == pending[id].Key || pending[id].Value < now) pending.Remove(id);
            }
            var h = Updated;
            if (h != null) h();
        }

        bool? RealEnabled(string id)
        {
            EndpointInfo e;
            if (id == null || !map.TryGetValue(id, out e)) return null;
            if (e.State == AudioController.DEVICE_STATE_DISABLED) return false;
            if (e.State == AudioController.DEVICE_STATE_ACTIVE || e.State == AudioController.DEVICE_STATE_UNPLUGGED) return true;
            return null;
        }

        /// <summary>null when the device is gone.</summary>
        public bool? IsEnabled(string id)
        {
            KeyValuePair<bool, DateTime> p;
            if (id != null && pending.TryGetValue(id, out p) && p.Value > DateTime.UtcNow && RealEnabled(id) != null) return p.Key;
            return RealEnabled(id);
        }

        public bool Exists(string id) { return RealEnabled(id) != null; }

        /// <summary>Visual state of a set of devices; null when none of them is present.</summary>
        public GState? StateOf(IEnumerable<string> ids)
        {
            int on = 0, off = 0;
            foreach (var id in ids)
            {
                bool? s = IsEnabled(id);
                if (s == null) continue;
                if (s.Value) on++; else off++;
            }
            if (on + off == 0) return null;
            return off == 0 ? GState.Active : on == 0 ? GState.Muted : GState.Mixed;
        }

        public List<DeviceView> Devices()
        {
            var list = new List<DeviceView>();
            foreach (var e in map.Values)
            {
                bool? en = IsEnabled(e.Id);
                if (en == null) continue;
                list.Add(Describe(e, en.Value));
            }
            return list.OrderBy(d => d.Kind == DeviceKind.Speaker ? 0 : d.Kind == DeviceKind.Headphones ? 1 : 2)
                       .ThenBy(d => d.Unplugged ? 1 : 0).ThenBy(d => d.Name).ToList();
        }

        public DeviceView Find(string id)
        {
            EndpointInfo e;
            bool? en = IsEnabled(id);
            if (id == null || en == null || !map.TryGetValue(id, out e)) return null;
            return Describe(e, en.Value);
        }

        static DeviceView Describe(EndpointInfo e, bool enabled)
        {
            var kind = e.FormFactor == 1 ? DeviceKind.Speaker : (e.FormFactor == 3 || e.FormFactor == 5) ? DeviceKind.Headphones : DeviceKind.Other;
            string d = e.Description ?? "";
            if (kind == DeviceKind.Other && (d.IndexOf("Alto-falante", StringComparison.OrdinalIgnoreCase) >= 0 || d.IndexOf("Speaker", StringComparison.OrdinalIgnoreCase) >= 0))
                kind = DeviceKind.Speaker;
            if (kind == DeviceKind.Other && (d.IndexOf("Fone", StringComparison.OrdinalIgnoreCase) >= 0 || d.IndexOf("Head", StringComparison.OrdinalIgnoreCase) >= 0))
                kind = DeviceKind.Headphones;
            return new DeviceView
            {
                Id = e.Id, Name = string.IsNullOrEmpty(d) ? "Dispositivo de áudio" : d, Sub = e.Interface ?? "",
                Kind = kind, Enabled = enabled, Unplugged = e.State == AudioController.DEVICE_STATE_UNPLUGGED
            };
        }

        /// <summary>The Realtek speakers (the device the app was built for); null if absent.</summary>
        public string DefaultSpeakerId()
        {
            var pick = map.Values.Where(AudioController.IsRealtekSpeaker)
                .OrderBy(e => e.State == AudioController.DEVICE_STATE_ACTIVE ? 0 : e.State == AudioController.DEVICE_STATE_DISABLED ? 1 : 2)
                .FirstOrDefault();
            return pick == null ? null : pick.Id;
        }

        /// <summary>Switches devices. The new state is visible at once; Windows confirms it a few ms later.</summary>
        public void Set(IEnumerable<string> ids, bool enabled)
        {
            var todo = ids.Where(id => IsEnabled(id) != null && IsEnabled(id).Value != enabled).ToList();
            if (todo.Count == 0) return;
            var until = DateTime.UtcNow.AddSeconds(2.5);
            foreach (var id in todo) pending[id] = new KeyValuePair<bool, DateTime>(enabled, until);
            var h = Updated;
            if (h != null) h();

            System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                var failed = new List<string>();
                foreach (var id in todo)
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    int hr = AudioController.SetEnabled(id, enabled);
                    Log.Info(string.Format("Set {0} -> {1}: hr=0x{2:X8} in {3} ms", id, enabled ? "on" : "off", hr, sw.ElapsedMilliseconds));
                    if (hr != 0) failed.Add(id);
                }
                ui.BeginInvoke(new Action(() =>
                {
                    foreach (var id in failed) pending.Remove(id);
                    Refresh();
                    if (failed.Count > 0) { var f = Failed; if (f != null) f(failed); }
                }));
                // Safety net: re-read once more after the driver has settled.
                ui.BeginInvoke(new Action(() =>
                {
                    var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) };
                    t.Tick += delegate { t.Stop(); Refresh(); };
                    t.Start();
                }));
            });
        }

        public void Dispose() { ctl.Dispose(); }
    }
}
