"""Add a Vietnamese source font to the existing dynamic Caveat fallback.
This is a separate, optional patch for Steam 27442193. All original
font assets, baked character tables, and localized strings are preserved.
"""
import hashlib, struct, gzip, mmap
from pathlib import Path
pack=struct.pack
def aligned_string(s):
    b=s.encode()
    return pack('<I',len(b))+b+bytes(-len(b)%4)
def create_font_patch(source,header,tablepos,count,delta,translation):
    assert count==153628 and tablepos==14064
    base=len(header)
    sz=source.stat().st_size
    def asset(j):
        k,off,n,t=struct.unpack_from('<qqIi',header,tablepos+(j-1)*24)
        assert j==k
        return base+off,n,t
    def data(j):
        pos,n,_=asset(j)
        with source.open('rb') as f:
            f.seek(pos)
            return f.read(n)
    # Unity Font, serialized using the build's native font layout and material.
    template=data(6809)
    assert template.startswith(aligned_string('CaveatBrush-Regular'))
    ttf=Path('src/SoTayViet-Regular.ttf').read_bytes()
    assert ttf[:4]==b'\0\1\0\0'
    buf=aligned_string('SoTayViet-Regular')+template[24:88]+pack('<I',len(ttf))+ttf+bytes(-len(ttf)%4)
    buf+=template[-42:-26]+aligned_string('So Tay Viet')+template[-10:]
    assert template[-26:-10]==aligned_string('Caveat Brush')
    # m_SourceFontFile is empty. Check the neighboring populated dynamic font
    # and atlas format, then point only this empty field at our appended Font.
    fallback=data(131809)
    assert fallback[28:].startswith(aligned_string('Caveat-Variable Dynamic'))
    assert fallback[408:448]==pack('<iiiqiiiii',4117,0,0,0,0,1,0,0,0)
    assert data(131903)[352:392]==pack('<iiiqiiiii',4117,0,0,6817,0,1,0,0,0)
    assert data(132787)[188:200]==pack('<iq',0,131809)
    # Insert one 24-byte object entry before script references. Original data
    # is shifted by 64 bytes to keep all existing object alignment intact.
    meta=struct.unpack_from('>I',header,20)[0]
    assert meta+48<=base and struct.unpack_from('>Q',header,32)[0]==base
    start=sz+delta+64
    pad=(-start)%16
    total=start+pad+len(buf)
    extra=pack('<qqIi',count+1,sz+delta+pad-base,len(buf),asset(6809)[2])
    assert translation[0][:2]==(24,8)
    ops=[(20,20,pack('>IQQ',meta+24,total,base+64)),(tablepos-5,4,pack('<I',count+1)),
         (tablepos+count*24,0,extra),(base,0,bytes(40)),(asset(131809)[0]+420,8,pack('<q',count+1)),
         (sz,0,bytes(pad)+buf)]
    ops+=translation[1:]
    ops.sort(key=lambda t:t[0])
    digest=hashlib.sha256()
    with source.open('rb') as f,mmap.mmap(f.fileno(),0,access=mmap.ACCESS_READ) as raw:
        prev=0
        for a,n,b in ops:
            assert prev<=a and a+n<=sz and len(b)<=1048576
            digest.update(memoryview(raw)[prev:a]);digest.update(b)
            prev=a+n
        assert prev==sz
    with gzip.open('work/hand.gz','wb') as z:
        z.write(digest.digest()+pack('<i',len(ops)))
        for a,n,b in ops:z.write(pack('<iii',a,n,len(b))+b)
    print('So Tay Viet',total,digest.hexdigest())
