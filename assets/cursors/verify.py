import sys
import zipfile,struct,io,json
u=lambda b,i:struct.unpack_from('<I',b,i)[0]
z=zipfile.ZipFile(sys.argv[1] if len(sys.argv)>1 else 'gerados/kit.zip')
assert not z.testzip()
count=0;frames=0
for name in z.namelist():
 if not name.endswith('/manifest.json'):continue
 k=name.split('/')[0];meta=json.loads(z.read(name));assert len(meta['roles'])==17
 pack=zipfile.ZipFile(io.BytesIO(z.read('import/'+k+'.zip')))
 assert len(pack.namelist())==17
 for id,d in meta['roles'].items():
  for n,hot in d['hotspots'].items():
   f=id+('.ani' if d['frames']>1 else '.cur')
   b=z.read(k+'/sizes/'+n+'/'+f)
   if n=='32':assert pack.read(f)==b
   n=int(n);count+=1;offset=0
   if f.endswith('.ani'):
    assert b[:4]==b'RIFF' and u(b,4)==len(b)-8 and b[8:16]==b'ACONanih' and u(b,24)==16 and b[64:68]==b'fram'
    offset=68
   for j in range(d['frames']):
    if offset:
     assert b[offset:offset+4]==b'icon'
     r=b[offset+8:offset+8+u(b,offset+4)];offset+=8+len(r)
    else:r=b
    assert r[:6]==bytes([0,0,2,0,1,0]) and list(r[6:8])==[n,n] and list(r[10:14:2])==hot and u(r,14)==len(r)-22 and u(r,18)==22 and u(r,26)==n and u(r,30)==n*2
    assert len(r)==62+4*n*n+4*((n+31)//32)*n
    assert r[65+4*((n-hot[1]-1)*n+hot[0])],(k,id,n,j)
    frames+=1
   assert not offset or offset==len(b)
print(count,frames)
