import csv,os,io,re,gzip,struct,hashlib,sys,unicodedata,json,pathlib
from pathlib import Path
os.chdir(Path(__file__).resolve().parent.parent)
orig=Path(sys.argv[1]) if len(sys.argv)>1 else Path(r'D:\SteamLibrary\steamapps\common\Phasmophobia\Phasmophobia_Data\resources.assets')
sha='F123A6D2B41D36D3D5E53DFC41D35119C0F9141A89341074C602C6266C92F954'
backup=orig.parent.parent/'PhasmoVN_Backup'/'27442193'/'resources.assets.bak'
if len(sys.argv)==1 and backup.is_file():orig=backup
with orig.open('rb') as f:assert hashlib.file_digest(f,'sha256').hexdigest().upper()==sha,'Unsupported game files'
A=832704576
N=5503840
with orig.open('rb') as f:
 head=f.read(0x3889c0)
 f.seek(A); asset=f.read(N)
raw=asset[20:20+struct.unpack_from('<I',asset,16)[0]]
def table(d):return list(csv.reader(io.StringIO(d.decode(),newline=''),strict=True))
rows=table(raw)
en=[r[1] for r in rows]
assert len(rows)==2722 and all(len(r)==29 for r in rows)
Path('work').mkdir(exist_ok=True)
v={}
for p in sorted(Path('src').glob('vi*.txt')):
 for l in p.read_text(encoding='utf8').splitlines():
  if not l:continue
  n,line=l.split(' ',1)
  for i,s in enumerate(line.split('|'),int(n)):
   assert i not in v,i
   v[i]=en[i] if s=='=' else s.replace('\\n','\n')
for l in Path('src/ghosts.txt').read_text(encoding='utf8').splitlines():
 n,line=l.split(' ',1);s,t,w=line.split('|')
 v[int(n)]=s+('\n\nĐiểm mạnh - '+t if t else '')+'\n\nĐiểm yếu - '+w
for i in [0,2721,2695,2413,*range(726,750),*range(839,891),*range(988,1043),*range(1350,1365),*range(2502,2510),*range(1918,1963,4),*range(2279,2291)]:
 v[i]=en[i]
for i,j in [(2149,1849),(2153,1847),(2154,1845),(2155,1851),(2156,1854),(2157,1855),(2158,1856),(1764,1076),(2330,1076),(163,2673),(2268,1725)]:
 v[i]=v[j]
v[2328]=v[832]+'\n\nTìm đốm sáng ma ở phòng kế tiếp rồi <color=yellow>giữ nút Dùng</color> để quay bằng chứng!'
for i in range(1402,1411,3):
 v[i]=en[i];v[i+1]='Đã thăng hạng '+en[i];v[i+2]='Thăng hạng '+en[i]
for i in range(1411,1483,3):
 name=en[i].split(' Discovered')[0]
 v[i]='Phát hiện '+name;v[i+1]='Đã nhận diện '+name+' lần đầu và sống sót';v[i+2]='Nhận diện '+name+' lần đầu và sống sót'
for start,step,line in [(1920,4,'Tóc xoắn rẽ ngôi|Mái lệch|Tóc tết thấp|Tóc bob ngắn|Tóc bob dài rối|Tóc bob vén tai|Tóc cắt cao|Tóc tỉa tầng|Tóc vuốt ngược cổ điển|Tóc xù tỉa tầng'),(2090,2,'Quần jean|Quần kaki|Mũ lưỡi trai|Mũ len|Mũ len quả bông|Mũ tai bèo|Áo khoác GHD|Áo khoác bóng chày|Sơ mi dạ|Áo thun trơn'),(2334,2,'Đen|Xanh lá|Xanh cổ vịt|Xanh lơ|Xanh dương|Tím|Đỏ|Đồng|Bạc|Vàng'),(2356,2,'Ngôi sao|Nến|Thánh giá|Con cơ|Đầu lâu|Vòng triệu hồi|Dấu tay Obake'),(2536,2,'Nhẫn trơn|Nhẫn ngọc lục bảo|Nhẫn hồng ngọc|Nhẫn Celtic|Nhẫn bện|Nhẫn họa tiết lá|Nhẫn uốn|Nhẫn lượn sóng|Kính vuông nguyên gọng|Kính tròn nửa gọng|Kính tròn gọng mảnh|Kính phi công gọng mảnh|Khuyên tai nong|Khuyên tai tròn|Khuyên tai đinh|Khuyên mày tròn|Khuyên mày thanh|Khuyên môi đinh|Khuyên mũi tròn|Khuyên mũi đinh|Râu vừa|Áo ba lỗ|Áo thun cổ tim|Áo giữ nhiệt dài tay|Áo dài tay họa tiết|Áo Henley|Sơ mi sơ vin|Sơ mi cài nút|Áo len kèm dây đeo|Áo ghi lê cổ điển|Áo nỉ có khóa|Sơ mi dạ|Áo khoác len|Áo khoác len họa tiết|Áo phản quang|Áo khoác phi công|Quần túi hộp|Quần ôm|Quần ôm họa tiết|Quần jean rách|Quần jean xắn gấu|Quần jean ống loe|Quần jean bó|Quần jean của Saga Anderson|Bốt của Saga Anderson|Giày tây của Alan Wake|Bốt|Giày tennis|Bốt buộc dây|Giày lười|Giày vải xỏ chân|Giày lười ca rô|Giày Oxford|Giày thể thao cổ cao|Bốt Chelsea|Bốt leo núi|Bốt leo núi rằn ri|Mũ phớt dẹt|Mũ dạ dẹt|Mũ cói|Mũ chuông|Khăn trùm đầu|Khăn trùm đầu họa tiết|Mũ nồi|Mũ phớt|Mũ cao bồi|Mũ lông che tai')]:
 for i,s in enumerate(line.split('|')):v[start+i*step]=s
for i,s in enumerate(en):
 if 'In singleplayer mode' in s and (m:=re.search(r'(\d+)x',s)):
  v[i]='Chơi đơn, sống sót và hoàn thành trong cùng một hợp đồng với hệ số thưởng từ x'+m[1]+' trở lên\n - Xác định đúng loại ma\n - Hoàn thành mọi mục tiêu phụ\n - '+('Ghi được chính con ma qua ảnh, video hoặc âm thanh' if 'audio' in s else 'Chụp ảnh ma')
 if m:=re.match(r'Unlocked by reaching ([\d,]+) Legacy Points',s):
  v[i]='Mở khóa khi đạt '+m[1]+' điểm cũ trước cập nhật Ascension.'
 if m:=re.fullmatch(r'Level (\d+)',s):v[i]='Cấp '+m[1]
 if m:=re.match(r'Prestige Level (\d+) T-Shirt',s):v[i]='Áo thun thăng hạng '+m[1]
 if 'Get promoted to Prestige Level' in s:
  v[i]=s.replace('Badge ','Huy hiệu ').replace('Card ','Thẻ ').replace(': Get promoted to Prestige Level ',' – Thăng hạng ')
 if re.search('Community Goal #|Personal Goal #',s) and not i in v:
  tr=s.replace('Badge ','Huy hiệu ').replace('Card ','Thẻ ').replace('Help complete Community Goal','Góp sức đạt mục tiêu cộng đồng').replace('Complete Personal Goal','Đạt mục tiêu cá nhân').replace(' during ',' trong sự kiện ')
  if not re.search('the | you |This | and |\\bfor\\b|Unlock',tr):v[i]=tr
for l in Path('src/odd.txt').read_text(encoding='utf8').splitlines():
 n,line=l.split(' ',1)
 for k,s in enumerate(line.split('|')):v[int(n)+k*2]=s
for i in [1890,1891,2034,2037,2038,2039,2042,2080,2083,2084,2085,2088]:
 s=en[i].strip().replace('Card ','Thẻ ').replace('Badge ','Huy hiệu ').replace(': ',' – ')
 for a,b in [('Watch a Phasmophobia Twitch stream','Xem Phasmophobia trên Twitch'),('Watch a Kinetic Games Partner Twitch stream','Xem đối tác Kinetic Games phát trực tiếp trên Twitch'),('Log into','Đăng nhập'),('on select dates in','vào các ngày chỉ định trong tháng'),('March','3'),('July','7'),('August','8'),('September','9'),('October','10'),('November','11'),('Please note – GHD has no official connection to this group.','GHD không có liên hệ chính thức với nhóm này.'),('Engage at your own risk.','Bạn tự chịu rủi ro khi tham gia.')]:s=s.replace(a,b)
 v[i]=s
bytext={en[i]:s for i,s in v.items() if s!=en[i]}
for i,s in enumerate(en):
 if i not in v and s in bytext:v[i]=bytext[s]
for i in range(1411,1483,3):
 if 'survive' not in en[i+2]:v[i+1]=v[i+1].replace(' và sống sót','');v[i+2]=v[i+2].replace(' và sống sót','')
assert len(v)==len(rows),set(range(len(rows)))-v.keys()
out=[]
review=[]
for i,s in enumerate(en):
 val=v.get(i,s)
 if i not in v:
  review.append(str(i)+' '+val.replace('\n',' ')[:105])
 assert val and re.findall(r'<[^>]+>|\[.+?\]|@|https?://\S+',s)==re.findall(r'<[^>]+>|\[.+?\]|@|https?://\S+',val),(i,s,val)
 out.append(unicodedata.normalize('NFC',val))
Path('work/review').write_text('\n'.join(review),encoding='utf8')
Path('work/vi.json').write_text(json.dumps(out,ensure_ascii=False,indent=1),encoding='utf8')
print('Manual/rules',len(v),'MT',len(review),'Changed',sum(x!=y for x,y in zip(en,out)))
# Find the exact English field boundaries, including quoted multiline fields.
field=re.compile(rb'(?:"(?:[^"]|"")*"|[^,"\r\n]*)(,|\r\n|\n|\r|$)')
pos=0;spans=[]
for row in rows:
 for j in range(29):
  m=field.match(raw,pos)
  assert m and (m[1]==b',')==(j<28),(pos,raw[pos:pos+40])
  if j==1:spans.append((pos,m.start(1)))
  pos=m.end()
assert pos==len(raw)
def patch(accent):
 edits=[]
 for i,(a,b) in enumerate(spans):
  val=out[i]
  if val==en[i]:continue
  if not accent:val=''.join(c for c in unicodedata.normalize('NFD',val.replace('đ','d').replace('Đ','D')) if not unicodedata.combining(c))
  data=val.encode()
  if any(c in val for c in ',"\n\r'):data=b'"'+data.replace(b'"',b'""')+b'"'
  edits.append((A+20+a,b-a,data))
 def render(data,shift,ops):
  res=bytearray();p=0
  for start,n,vv in ops:
   assert start-shift>=p
   res.extend(data[p:start-shift]);res.extend(vv);p=start-shift+n
  res.extend(data[p:]);return res
 revised=render(raw,A+20,edits)
 check=table(revised)
 assert len(check)==len(rows) and all(x[0]==y[0] and x[2:]==y[2:] for x,y in zip(rows,check))
 if accent:assert [r[1] for r in check]==out
 objsize=(20+len(revised)+3)&~3
 delta=((objsize+15)&~15)-N
 size=orig.stat().st_size
 ops=[(24,8,struct.pack('>Q',size+delta))]
 # Unity v22 serialized file, all object data after localisation shifts by a multiple of 16.
 offset=158136-(6004-1)*24
 count=struct.unpack_from('<I',head,offset-5)[0]
 assert count==153628
 for j in range(count):
  ix=offset+24*j
  ident,off,length,typ=struct.unpack_from('<qqIi',head,ix)
  assert ident==j+1 and off+length+len(head)<=size
  if ident==6004:
   assert off+len(head)==A and length==N
   ops.append((ix+16,4,struct.pack('<I',objsize)))
  elif off+len(head)>A:ops.append((ix+8,8,struct.pack('<q',off+delta)))
 ops.append((A+16,4,struct.pack('<I',len(revised))))
 ops.extend(edits)
 ops.append((A+20+len(raw),N-20-len(raw),bytes(N+delta-20-len(revised))))
 with orig.open('rb') as f:
  digest=hashlib.sha256()
  digest.update(render(head,0,[o for o in ops if o[0]<A]))
  f.seek(len(head))
  while f.tell()<A:digest.update(f.read(min(2**22,A-f.tell())))
  digest.update(render(asset,A,[o for o in ops if o[0]>=A]))
  f.seek(A+N)
  while block:=f.read(2**22):digest.update(block)
 print(accent,delta,len(ops),digest.hexdigest())
 with gzip.open('work/'+('vn' if accent else 'ascii')+'.gz','wb') as z:
  z.write(digest.digest()+struct.pack('<i',len(ops)))
  for start,n,vv in ops:z.write(struct.pack('<iii',start,n,len(vv))+vv)
 if accent:
  from font_patch import create_font_patch
  create_font_patch(orig,head,offset,count,delta,ops)
patch(True);patch(False)
