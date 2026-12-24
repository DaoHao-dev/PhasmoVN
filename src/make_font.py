"""Build So Tay Viet using the OFL Caveat variable font from Google Fonts.
python src/make_font.py path/to/Caveat[wght].ttf  (requires fontTools)
All new Vietnamese glyphs are precomposed for NFC Unity text.
"""
import sys, unicodedata as ud
from pathlib import Path
root=Path(__file__).resolve().parent
sys.path.insert(0,str(root.parent/'work/fontlib'))
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.recordingPen import DecomposingRecordingPen
f=instantiateVariableFont(TTFont(sys.argv[1],recalcTimestamp=False),{'wght':600})
if 'STAT' in f:del f['STAT']
gly=f['glyf']; cmap=f.getBestCmap(); gs=f.getGlyphSet()
assert f['head'].unitsPerEm==1000 and f['hmtx']['a'][0]==443
def draw(pen,key,x=0,y=0,sx=1,sy=1):
    r=DecomposingRecordingPen(gs)
    gs[key].draw(r)
    r.replay(TransformPen(pen,(sx,0,0,sy,x,y)))
def place(pen,key,cx,bottom,sx=1,sy=1):
    g=gly[key]
    draw(pen,key,cx-(g.xMin+g.xMax)*sx/2,bottom-g.yMin*sy,sx,sy)
def hook(pen,x,y,s=1):
    p=TransformPen(pen,(s,0,0,s,x,y))
    p.moveTo((-38,9));p.qCurveTo((-54,29),(-22,51))
    p.qCurveTo((29,80),(36,108));p.qCurveTo((37,123),(3,118))
    p.qCurveTo((-20,116),(-45,102));p.qCurveTo((-71,92),(-78,116))
    p.qCurveTo((-83,140),(-50,154));p.qCurveTo((26,190),(76,152))
    p.qCurveTo((115,120),(82,74));p.qCurveTo((56,37),(-9,3))
    p.qCurveTo((-28,-5),(-38,9));p.closePath()
def horn(pen,x,y):
    p=TransformPen(pen,(1,0,0,1,x,y))
    p.moveTo((0,5));p.qCurveTo((-13,24),(10,42))
    p.qCurveTo((74,75),(72,128));p.qCurveTo((66,163),(91,169))
    p.qCurveTo((115,175),(133,148));p.qCurveTo((150,89),(99,36))
    p.qCurveTo((39,-23),(0,5));p.closePath()
def build(ch):
    parts=ud.normalize('NFD',ch);c=parts[0];hi=c.isupper()
    pen=TTGlyphPen(None)
    hat='\u0302' in parts; arc='\u0306' in parts; tail='\u031b' in parts
    g=cmap[ord(c)]
    if c=='i' and '\u0309' in parts:g='dotlessi'
    draw(pen,g)
    mid={'a':370,'A':521,'e':331,'E':539,'i':267,'I':447,'o':335,'O':505,'u':317,'U':497,'y':327,'Y':558}[c]
    if tail:horn(pen,*{'o':(365,296),'O':(552,551),'u':(384,288),'U':(627,576)}[c])
    stacked=hat or arc
    y=722 if hi else 431
    if stacked:
        place(pen,'breve' if arc else 'circumflex',mid,y,.91,.82)
    if '\u0323' in parts:
        pos={'a':(204,-149),'A':(188,-203),'e':(168,-145),'E':(205,-178),'o':(168,-141),'O':(230,-198),'u':(169,-161),'U':(226,-200),'y':(274,-180),'Y':(200,-217)}
        place(pen,'dotbelowcomb',*pos[c],.87,.87)
    else:
        tone=next((x for x in parts if x in '\u0300\u0301\u0303\u0309'),None)
        if tone:
            if tail:mid-=29
            if tone=='\u0303':
                place(pen,'tilde',mid+(62 if stacked else 5),y+(156 if stacked else 11),.9 if stacked or tail else 1,.82 if stacked else .95)
            elif tone=='\u0309':
                if stacked:hook(pen,mid+(57 if arc else 141),y+(150 if arc else 81),.81)
                else:hook(pen,mid+17,y-5,1)
            else:
                acute=tone=='\u0301'
                if stacked:
                    xx=mid+(169 if acute else -102) if hat else mid+(84 if acute else 34)
                    place(pen,'acute' if acute else 'grave',xx,y+(147 if arc else (86 if acute else 113)),.84,.79)
                else:place(pen,'acute' if acute else 'grave',mid+(33 if acute else -20),y,.93,.94)
    glyph=pen.glyph();glyph.recalcBounds(gly)
    gn='uni%04X'%ord(ch)
    gly[gn]=glyph
    f['hmtx'][gn]=(f['hmtx'][g][0]+(35 if tail else 0),glyph.xMin)
    for st in f['cmap'].tables:
        if st.isUnicode():st.cmap[ord(ch)]=gn
    return glyph.yMax
alphabet=set(range(0x1ea0,0x1efa))|set(map(ord,'ĂăÂâĐđÊêÔôƠơƯưÀÁÃÈÉÌÍÒÓÕÙÚÝàáãèéìíòóõùúýĨĩŨũ'))
todo=sorted(alphabet-set(cmap))
assert len(todo)==80
top=max(build(chr(u)) for u in todo)
for id_,s in {1:'So Tay Viet',2:'Regular',3:'1.001;STVN;SoTayViet-Regular',4:'So Tay Viet Regular',5:'Version 1.001',6:'SoTayViet-Regular',10:'Vietnamese adaptation of Caveat, weight 600. Adds eighty Vietnamese characters. SIL Open Font License 1.1.',13:(root/'OFL-Caveat.txt').read_text(encoding='utf8')}.items():
    f['name'].removeNames(nameID=id_);f['name'].setName(s,id_,3,1,0x409)
f['name'].removeNames(nameID=25)
f['OS/2'].usWinAscent=max(top+20,f['OS/2'].usWinAscent)
f['OS/2'].ulCodePageRange1|=1<<8
f['OS/2'].recalcUnicodeRanges(f)
dest=root/'SoTayViet-Regular.ttf'
f.save(dest)
print(dest,top,len(todo))
ft=TTFont(dest)
assert alphabet.issubset(ft.getBestCmap())
for uc in alphabet:
    gl=ft['glyf'][ft.getBestCmap()[uc]]
    assert gl.numberOfContours and gl.xMax>gl.xMin and gl.yMax>gl.yMin
