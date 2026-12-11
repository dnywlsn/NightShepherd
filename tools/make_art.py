import cairocffi as cairo, math, random
S=256
def surf(w=S,h=S):
    s=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); c=cairo.Context(s); c.set_antialias(cairo.ANTIALIAS_BEST); return s,c
def rgb(h):
    h=h.lstrip('#'); h=''.join(ch*2 for ch in h) if len(h)==3 else h; return tuple(int(h[i:i+2],16)/255 for i in (0,2,4))
def ell(c,cx,cy,rx,ry,fill,line=None,lw=3,rot=0):
    c.save(); c.translate(cx,cy); c.rotate(rot); c.scale(rx,ry); c.arc(0,0,1,0,2*math.pi); c.restore()
    c.set_source_rgb(*rgb(fill)); 
    if line: c.fill_preserve(); c.set_source_rgb(*rgb(line)); c.set_line_width(lw); c.stroke()
    else: c.fill()
def poly(c,pts,fill,line=None,lw=3):
    c.move_to(*pts[0]); [c.line_to(*p) for p in pts[1:]]; c.close_path()
    c.set_source_rgb(*rgb(fill))
    if line: c.fill_preserve(); c.set_source_rgb(*rgb(line)); c.set_line_width(lw); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
    else: c.fill()
def rrect(c,x,y,w,h,r,fill,line=None,lw=3):
    c.new_sub_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+h-r,r,0,math.pi/2); c.arc(x+r,y+h-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,3*math.pi/2); c.close_path()
    c.set_source_rgb(*rgb(fill))
    if line: c.fill_preserve(); c.set_source_rgb(*rgb(line)); c.set_line_width(lw); c.stroke()
    else: c.fill()
def shadow(c,cx,cy,rx,ry):
    c.save(); c.translate(cx,cy); c.scale(rx,ry); c.arc(0,0,1,0,2*math.pi); c.restore(); c.set_source_rgba(0,0,0,0.28); c.fill()

def wolf():
    s,c=surf(); shadow(c,128,150,60,86)
    O='#2B2F3A'
    ell(c,128,224,15,32,'#6E7482',O)            # tail
    ell(c,128,246,9,10,'#2B2F3A')
    for x,y in [(76,122),(180,122),(80,190),(176,190)]: ell(c,x,y,14,22,'#4F5461',O)
    ell(c,128,150,48,70,'#7B8190',O,4)           # body
    ell(c,128,152,22,54,'#5B6070')               # back stripe
    ell(c,128,84,38,34,'#9097A6',O,4)            # head
    ell(c,96,92,12,16,'#C9CEDA',rot=0.4); ell(c,160,92,12,16,'#C9CEDA',rot=-0.4)  # cheeks
    ell(c,128,46,19,26,'#A9AFBC',O,4)            # snout
    ell(c,128,24,9,7,'#111')                     # nose
    poly(c,[(96,70),(88,26),(122,56)],'#7B8190',O,4); poly(c,[(160,70),(168,26),(134,56)],'#7B8190',O,4)
    poly(c,[(98,64),(94,38),(114,56)],'#E8A0A8'); poly(c,[(158,64),(162,38),(142,56)],'#E8A0A8')
    for x in (110,146):
        ell(c,x,72,7,6,'#F2D13A',O,2); ell(c,x,72,2.5,4.5,'#111')
    c.set_source_rgb(*rgb('#111')); c.set_line_width(3); c.move_to(128,31); c.line_to(128,50); c.stroke()
    return s
def fox():
    s,c=surf(); shadow(c,128,150,56,86)
    O='#5A2A0E'
    ell(c,128,222,26,36,'#E8732B',O,4); ell(c,128,246,16,12,'#FFF3E0',O,3)   # bushy tail + white tip
    for x,y in [(86,126),(170,126),(90,186),(166,186)]: ell(c,x,y,12,20,'#3A2214',O)
    ell(c,128,150,40,64,'#E8732B',O,4)
    ell(c,128,170,18,36,'#F6D9B5')                # belly stripe
    ell(c,128,86,36,30,'#EE7F34',O,4)
    poly(c,[(92,104),(128,96),(164,104),(128,66)],'#FFF3E0')   # white cheeks
    ell(c,128,48,15,26,'#F7E6D0',O,4)
    ell(c,128,26,8,6,'#111')
    poly(c,[(92,76),(80,22),(120,60)],'#E8732B',O,4); poly(c,[(164,76),(176,22),(136,60)],'#E8732B',O,4)
    poly(c,[(88,48),(80,22),(102,40)],'#2B1810'); poly(c,[(168,48),(176,22),(154,40)],'#2B1810')
    for x in (112,144):
        ell(c,x,78,6,5,'#FFD23A',O,2); ell(c,x,78,2,4,'#111')
    return s
def eagle():
    s,c=surf(); shadow(c,128,140,100,60)
    O='#2A1A0C'
    # wings
    for sx in (1,-1):
        def X(x): return 128+sx*(x-128)
        pts=[(X(112),104),(X(60),84),(X(14),112),(X(22),126),(X(10),140),(X(26),152),(X(18),170),(X(50),170),(X(108),150)]
        poly(c,[(X(a),b) if False else (a if sx==1 else 256-a,b) for a,b in [(112,104),(60,84),(14,112),(22,126),(10,140),(26,152),(18,170),(50,170),(108,150)]],'#7A5530',O,4)
        poly(c,[(a if sx==1 else 256-a,b) for a,b in [(104,116),(56,108),(34,126),(40,140),(104,140)]],'#A47A45')
    # tail
    poly(c,[(106,160),(150,160),(166,238),(90,238)],'#6B4A2B',O,4)
    for y in (186,208): c.set_source_rgb(*rgb('#EADBC0')); c.set_line_width(7); c.move_to(100,y); c.line_to(156,y); c.stroke()
    ell(c,128,128,24,52,'#6B4A2B',O,4)           # body
    ell(c,128,128,12,36,'#8A653A')
    ell(c,128,78,19,19,'#F5F0E4',O,3)            # head
    poly(c,[(118,64),(128,36),(138,64)],'#F2B91E',O,3)  # beak
    for x in (119,137): ell(c,x,76,3.5,3.5,'#111')
    c.set_source_rgb(*rgb(O)); c.set_line_width(4); c.move_to(112,64); c.line_to(122,70); c.stroke(); c.move_to(144,64); c.line_to(134,70); c.stroke()
    return s
def sheep():
    s,c=surf(); shadow(c,128,150,70,76)
    O='#B9B9AE'
    for x,y in [(88,212),(168,212)]: ell(c,x,y,10,14,'#3D3D45')
    random.seed(4)
    pts=[(128,150),(88,120),(168,120),(78,160),(178,160),(98,196),(158,196),(128,110),(128,196),(66,140),(190,140)]
    for x,y in pts: ell(c,x,y,38,36,'#F4F4EE',O,3)
    for x,y in pts[:7]: ell(c,x,y,32,30,'#FBFBF7')
    ell(c,128,70,24,28,'#4A4A52','#2A2A30',3)
    ell(c,98,72,10,15,'#4A4A52','#2A2A30',3,rot=0.6); ell(c,158,72,10,15,'#4A4A52','#2A2A30',3,rot=-0.6)
    ell(c,128,96,32,16,'#F4F4EE')             # fringe
    for x in (118,138): ell(c,x,66,4.5,5,'#fff'); ell(c,x,67,2,2.5,'#111')
    ell(c,128,84,6,4,'#C98A8A')
    return s
def player():
    s,c=surf(); shadow(c,128,150,62,50)
    O='#1E2F4A'
    c.set_source_rgb(*rgb('#6B4A2B')); c.set_line_width(7); c.move_to(54,40); c.line_to(54,214); c.stroke()   # staff
    ell(c,54,36,10,8,'#6B4A2B','#3A2614',2)
    ell(c,128,152,58,34,'#3B6EA8',O,4)           # shoulders
    ell(c,70,150,16,13,'#2F5A8C',O,3); ell(c,60,142,10,9,'#F0C7A0','#8A5A36',2)   # left arm + hand on staff
    ell(c,186,150,16,13,'#2F5A8C',O,3); ell(c,196,134,10,9,'#F0C7A0','#8A5A36',2)  # right arm + hand
    # lantern glow + body
    g=cairo.RadialGradient(204,104,4,204,104,52); g.add_color_stop_rgba(0,1,0.85,0.3,0.85); g.add_color_stop_rgba(1,1,0.85,0.3,0)
    c.set_source(g); c.arc(204,104,52,0,2*math.pi); c.fill()
    rrect(c,192,86,24,34,5,'#F2B84B','#6B3E0A',3); ell(c,204,104,6,9,'#FFF3B0')
    c.set_source_rgb(*rgb('#6B3E0A')); c.set_line_width(3); c.move_to(196,86); c.curve_to(196,74,212,74,212,86); c.stroke()
    ell(c,128,134,24,24,'#F0C7A0','#8A5A36',3)   # head
    ell(c,128,128,42,40,'#B98B3E','#6B4A1A',4)   # hat brim
    ell(c,128,128,22,21,'#D2A24E','#8A6226',3)   # crown
    return s
def oil():
    s,c=surf(); shadow(c,128,150,56,76)
    O='#4A1408'
    rrect(c,74,66,108,150,22,'#C8402A',O,5)
    rrect(c,74,66,108,40,18,'#A83020',O,4)
    rrect(c,100,40,56,32,8,'#8C8C94','#3A3A40',4)           # cap
    poly(c,[(156,52),(196,34),(200,46),(160,66)],'#8C8C94','#3A3A40',3)   # spout
    rrect(c,86,128,84,6,3,'#E8604A'); 
    # drop symbol
    c.move_to(128,134); c.curve_to(106,164,108,190,128,192); c.curve_to(148,190,150,164,128,134); c.close_path(); c.set_source_rgb(*rgb('#F6C84B')); c.fill_preserve(); c.set_source_rgb(*rgb('#6B3E0A')); c.set_line_width(3); c.stroke()
    return s
def ground():
    W=512; s,c=surf(W,W); c.set_source_rgb(*rgb('#1D3A33')); c.paint(); random.seed(11)
    cols=['#24463C','#193229','#2A5244','#16302A']
    for i in range(1600):
        x=random.random()*W; y=random.random()*W; h=random.uniform(8,20); a=random.uniform(-0.5,0.5); col=random.choice(cols)
        for dx in (-W,0,W):
            for dy in (-W,0,W):
                c.set_source_rgb(*rgb(col)); c.set_line_width(2.4); c.move_to(x+dx,y+dy); c.line_to(x+dx+h*math.sin(a),y+dy-h*math.cos(a)); c.stroke()
    for i in range(14):
        x=random.random()*(W-40)+20; y=random.random()*(W-40)+20; col=random.choice(['#E8E4C9','#F2B84B','#C9B6E8'])
        for k in range(5):
            ell(c,x+6*math.cos(k*1.256),y+6*math.sin(k*1.256),3.4,3.4,col)
        ell(c,x,y,2.6,2.6,'#8A6A20')
    for i in range(5):
        x=random.random()*(W-60)+30; y=random.random()*(W-60)+30; ell(c,x,y,14,9,'#4C5A57','#2E3A38',2); ell(c,x-3,y-2,8,4,'#6B7A76')
    return s
for n,f in [('wolf',wolf),('fox',fox),('eagle',eagle),('sheep',sheep),('player',player),('oilcan',oil),('ground',ground)]:
    f().write_to_png(n+'.png')
print('ok')
