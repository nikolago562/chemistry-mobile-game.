import { mkdirSync, writeFileSync } from 'node:fs';
import { crc32, deflateSync } from 'node:zlib';

const output = new URL('./', import.meta.url);
mkdirSync(output, { recursive: true });

function picture(width, height, scale = 1) {
  const pixels = Buffer.alloc(width * height * 4);
  const colors = new Map();
  function rect(x, y, w, h, color) {
    const l = Math.max(0, Math.round(x * scale)), t = Math.max(0, Math.round(y * scale));
    const r = Math.min(width, Math.round((x + w) * scale)), b = Math.min(height, Math.round((y + h) * scale));
    if (r <= l || b <= t) return;
    if (!colors.has(color)) colors.set(color, Buffer.from(color.slice(1) + 'ff', 'hex'));
    for (let row = t; row < b; row++) pixels.fill(colors.get(color), (row * width + l) * 4, (row * width + r) * 4);
  }
  function poly(points, color) {
    const heights = points.map(([,y]) => y);
    for (let row = Math.floor(Math.min(...heights) * scale); row < Math.ceil(Math.max(...heights) * scale); row++) {
      const y = (row + .5) / scale, list = [];
      for (let i = 0; i < points.length; i++) {
        const [a,b] = points[i], [c,d] = points[(i+1) % points.length];
        if ((b > y) !== (d > y)) list.push(a + (y - b) * (c - a) / (d - b));
      }
      list.sort((a,b) => a-b);
      for (let i=0; i<list.length; i+=2)
        rect(list[i], row / scale, list[i+1] - list[i], 1/scale, color);
    }
  }
  return { width, height, pixels, rect, poly };
}

function png(name, art) {
  function chunk(type, data) {
    const body = Buffer.concat([Buffer.from(type), data]);
    const length = Buffer.alloc(4), checksum = Buffer.alloc(4);
    length.writeUInt32BE(data.length);
    checksum.writeUInt32BE(crc32(body));
    return Buffer.concat([length, body, checksum]);
  }
  const head = Buffer.alloc(13);
  head.writeUInt32BE(art.width); head.writeUInt32BE(art.height, 4);
  head[8]=8; head[9]=6;
  const stride = art.width*4, data = Buffer.alloc((stride+1)*art.height);
  for (let y=0;y<art.height;y++) art.pixels.copy(data,y*(stride+1)+1,y*stride,(y+1)*stride);
  writeFileSync(new URL(name+'.png', output), Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),
    chunk('IHDR', head), chunk('IDAT', deflateSync(data)), chunk('IEND', Buffer.alloc(0))]));
}

const studies = [
  { key:'a', name:'ROUND CHIBI', ppu:16, hair:'pigtails', top:19, ink:'#443744', dark:'#5a3c49', light:'#97606a',
    skin:'#edb583', skinShade:'#c2856d', fabric:'#f8e3c2', shadow:'#c9b999', badge:'#ba7389', pants:'#536078', boots:'#383a50' },
  { key:'b', name:'SOFT WORKWEAR', ppu:24, hair:'sweep', top:18, ink:'#313e49', dark:'#433f49', light:'#6e6270',
    skin:'#d89669', skinShade:'#ac6c56', fabric:'#f3ead6', shadow:'#bac9bf', badge:'#4a928c', pants:'#657482', boots:'#414d5e' },
  { key:'c', name:'CHUNKY RETRO', ppu:16, hair:'curls', top:18, ink:'#333c47', dark:'#372f3d', light:'#694e56',
    skin:'#ae7357', skinShade:'#85503f', fabric:'#b4c8b0', shadow:'#7c9c8f', badge:'#d79b52', pants:'#5f5d72', boots:'#42465c' },
  { key:'d', name:'TALL AND SIMPLE', ppu:24, hair:'bob', top:17, ink:'#363b49', dark:'#553d49', light:'#916572',
    skin:'#f0c090', skinShade:'#cb9076', fabric:'#e8e6cf', shadow:'#b8c2b5', badge:'#b76e6e', pants:'#535a72', boots:'#3e465a' }
];

function character(k, view, stride = false) {
  const art = picture(k.ppu*1.5, k.ppu*2.25, k.ppu/16);
  const {rect:r,poly:p} = art;
  const side = view === 'side', back = view === 'back';
  const top = k.top + (stride ? 0.5 : 0), ink = k.ink;
  const narrower = k.key === 'd' ? 1 : 0;
  const arm = stride ? 1.5 : 0;
  const foot = stride ? 1.5 : 0;
  const boots = k.boots;

  p([[6+narrower,27],[18-narrower,27],[19,34-foot],[17,35-foot],[13,35-foot],[12,31],[11,35],[6,35],[5,33]],ink);
  p([[7+narrower,28],[17-narrower,28],[18,33-foot],[14,33-foot],[12,30],[10,33],[6,33]],k.pants);
  if (!side) {
    r(6,33,5,1,boots); r(13,33-foot,5,1,boots);
  } else {
    r(7-foot,32,6,2,boots); r(13+foot,32-foot,6,2,boots);
  }

  const l=3+narrower, q=21-narrower;
  p([[8,top-1],[15,top-1],[18,top+1],[q,top+4],[q,top+10-arm],[18,top+11-arm],
    [18,top+13],[6,top+13],[6,top+10+arm],[l,top+11+arm],[l-1,top+8+arm],[l,top+3]],ink);
  p([[8,top],[15,top],[17,top+2],[q-1,top+5],[q-1,top+9-arm],[17,top+10-arm],
    [17,top+12],[7,top+12],[7,top+9+arm],[l,top+9+arm],[l,top+5]],k.fabric);
  p([[7,top+8],[10,top+10],[17,top+10],[17,top+12],[7,top+12]],k.shadow);
  r(l,top+8+arm,2,2,k.skin); r(q-2,top+8-arm,2,2,k.skin);
  if (!back) {
    const collar = side ? 14 : 11;
    p([[collar-3,top],[collar+4,top],[collar+4,top+2],[collar+1,top+4],[collar-1,top+3]],k.shadow);
    p([[collar-1,top],[collar+3,top],[collar+2,top+3],[collar+1,top+8],[collar,top+9],[collar-1,top+5]],k.badge);
    r(side?14:14,top+6,3,2,k.shadow);
    r(side?14:14,top+6,3,1,k.fabric);
    if (k.key==='c') {r(8,top+3,1,7,k.badge); r(16,top+4,1,6,k.badge); r(9,top+8,7,2,k.badge);}
  } else {
    r(10,top+3,4,1,k.shadow);
    r(12,top+5,1,5,k.shadow);
  }

  const headTop = k.key==='a' ? 3 : k.key==='d' ? 4 : 3;
  const low = top + (k.key==='a' ? 1 : 0), cx=side?13:12;
  const left=k.key==='a' ? 4 : k.key==='d' ? 6 : 5;
  const right=side ? 21 : 24-left;
  if (k.hair==='pigtails') {
    p([[6,9],[2,11],[1,15],[2,20],[5,22],[8,20],[7,16],[9,12]],ink);
    p([[6,11],[3,12],[2,16],[3,20],[5,20],[6,18],[5,15],[7,13]],k.dark);
    if (!side) {
      p([[18,9],[21,11],[23,15],[22,20],[19,21],[16,19],[17,15],[15,12]],ink);
      p([[18,11],[20,12],[22,15],[21,19],[19,20],[18,18],[19,15],[17,12]],k.dark);
    }
  }
  if (k.hair==='bob') {
    p([[7,8],[17,7],[20,11],[21,21],[18,24],[15,22],[7,21],[4,22],[5,15]],ink);
    p([[8,10],[17,9],[19,12],[20,21],[17,22],[16,20],[8,20],[6,21],[7,14]],k.dark);
  }
  if (k.hair==='curls') {
    p([[4,8],[3,6],[5,3],[8,3],[9,1],[13,1],[15,2],[18,2],[20,4],[22,5],[22,9],[20,12],[6,12]],ink);
    p([[5,8],[4,6],[6,4],[9,4],[10,2],[13,2],[15,3],[18,3],[20,6],[21,6],[20,10],[6,11]],k.dark);
  }
  p([[left-1,headTop+5],[left+1,headTop+2],[cx-4,headTop],[cx+4,headTop],[right-1,headTop+2],
    [right+1,headTop+6],[right+1,low-5],[right-1,low-2],[cx+3,low],[cx-3,low],
    [left,low-2],[left-2,low-5]],ink);
  p([[left,headTop+6],[left+2,headTop+3],[cx-3,headTop+1],[cx+3,headTop+1],[right-2,headTop+3],
    [right,headTop+6],[right,low-5],[right-2,low-3],[cx+3,low-1],[cx-3,low-1],
    [left+1,low-3],[left-1,low-5]],k.dark);
  if (back) {
    p([[left+2,headTop+4],[cx-1,headTop+2],[cx+5,headTop+3],[cx+4,headTop+5],[left+2,headTop+7]],k.light);
    p([[left+1,low-6],[cx+2,low-4],[right-1,low-6],[right-3,low-3],[cx-2,low-2],[left+2,low-4]],k.light);
    if (k.hair==='pigtails') {r(3,13,2,2,k.badge); r(19,13,2,2,k.badge);}
    return art;
  }

  let hairline = [[left,low-8],[left+3,low-11],[cx,low-10],[cx+4,low-12],[right,low-8]];
  if (k.hair==='sweep') hairline = [[left,low-6],[left+2,low-8],[cx+1,low-10],[cx+4,low-13],[right,low-9]];
  if (k.hair==='curls') hairline = [[left+1,low-7],[left+2,low-10],[left+4,low-9],[cx+2,low-10],[cx+4,low-8],[right-1,low-9]];
  if (k.hair==='bob') hairline = [[left+1,low-6],[left+2,low-10],[cx+3,low-10],[right-1,low-8]];
  p([...hairline,[right,low-4],[right-3,low-2],[cx+2,low-1],[cx-3,low-1],[left+1,low-3]],k.skinShade);
  p([...hairline,[right-1,low-5],[right-4,low-3],[cx-3,low-3],[left+2,low-4]],k.skin);
  p([[left+1,headTop+6],[cx-2,headTop+2],[cx+5,headTop+2],[cx+3,headTop+4],[cx-2,headTop+4],[left+2,headTop+8]],k.light);
  const eyeY=low-7, eyeX=side?17:15;
  if (!side) r(k.key==='a'?8:9,eyeY,1.5,2,ink);
  r(eyeX,eyeY,1.5,2,ink);
  if (k.ppu===24) { r(eyeX,eyeY,0.65,0.65,k.fabric); }
  r(side?17:11,low-3.5,side?2:2.5,1,k.skinShade);
  if(k.key==='a') {
    r(2,13,2,2,k.badge); if(!side) r(20,13,2,2,k.badge);
    r(6,low-4.5,2,1,'#d59086'); r(16,low-4.5,2,1,'#d59086');
  }
  if(k.key==='d') {r(15,8,4,1.3,k.badge); r(16,9.3,2,1,'#e1a684');}
  if(k.key==='c') {r(7,5,2,1,k.light); r(15,4,2,1,k.light); r(19,6,1,1,k.light);}
  return art;
}

function place(target, image, dx, dy, zoom) {
  for (let y=0; y<image.height; y++) for (let x=0; x<image.width; x++) {
    const from=(y*image.width+x)*4;
    if (image.pixels[from+3]) target.rect(dx+x*zoom,dy+y*zoom,zoom,zoom,'#'+image.pixels.toString('hex',from,from+3));
  }
}

function room() {
  const art=picture(138,137);
  const {rect:r,poly:p}=art;
  r(0,0,138,137,'#a7b7a8');
  r(0,0,138,42,'#718c81');
  r(0,36,138,7,'#485e61');
  r(0,36,138,2,'#adc0aa');
  for(let y=47;y<137;y+=18){
    r(0,y,138,1,'#8fa596');
    for(let x=(y%4)*11;x<138;x+=34) r(x,y,1,18,'#8fa596');
  }
  p([[0,42],[37,42],[122,136],[66,136]],'#b8c2aa');
  r(7,5,54,25,'#374d57'); r(9,7,50,20,'#8ab3b7');
  p([[12,24],[27,8],[37,8],[23,24]],'#adceca'); r(33,7,2,20,'#d1d6be'); r(5,27,58,4,'#e2d7b8');
  r(94,6,33,23,'#405a60'); r(96,8,29,19,'#ece0c1');
  p([[100,23],[105,15],[112,18],[122,12],[124,13],[112,20],[106,17],[102,24]],'#4a8b84');
  r(71,58,63,5,'#83998d'); r(74,56,60,3,'#83998d');
  p([[76,39],[129,39],[135,49],[135,61],[131,61],[131,65],[126,65],[126,60],[80,60],[80,65],[75,65],[75,61],[70,61],[70,49]],'#364e57');
  p([[77,40],[128,40],[133,49],[72,49]],'#f5e7c8');
  r(71,49,63,2,'#fff0d0'); r(71,51,63,3,'#b9ad98');
  r(74,55,19,5,'#839b91'); r(112,55,19,5,'#9caf9f');
  r(79,56,6,1,'#405a60'); r(118,56,6,1,'#405a60');
  r(77,45,22,1,'#aa9f87'); r(78,43,16,2,'#6e9eaa'); r(82,38,2,6,'#405a60'); r(82,38,6,1,'#405a60');
  p([[109,31],[115,31],[115,33],[114,33],[114,38],[119,44],[118,46],[106,46],[105,44],[110,38],[110,33],[109,33]],'#354a54');
  p([[111,33],[113,33],[113,38],[117,44],[107,44],[111,38]],'#cde2d6');
  p([[109,41],[115,41],[117,44],[107,44]],'#5d9e8b');
  r(109,32,6,1,'#e3eed9');
  r(7,75,16,7,'#849a8c'); r(9,72,11,7,'#b49b81'); r(8,71,13,2,'#4e6267');
  p([[13,71],[12,63],[8,59],[11,58],[15,63],[19,57],[22,58],[19,62],[16,65],[15,71]],'#5e8d77');
  return art;
}

const font = {
 A:'010101111101101', B:'110101110101110', C:'011100100100011', D:'110101101101110', E:'111100110100111',
 F:'111100110100100', G:'011100101101011', H:'101101111101101', I:'111010010010111', J:'001001001101010',
 K:'101101110101101', L:'100100100100111', M:'101111111101101', N:'101111111111101', O:'010101101101010',
 P:'110101110100100', Q:'010101101111011', R:'110101110101101', S:'011100010001110', T:'111010010010010',
 U:'101101101101111', V:'101101101101010', W:'101101111111101', X:'101101010101101', Y:'101101010010010',
 Z:'111001010100111', 0:'111101101101111',1:'010110010010111',2:'110001010100111',3:'110001010001110',
 4:'101101111001001',5:'111100110001110',6:'011100110101010',7:'111001010010010',8:'010101010101010',
 9:'010101011001110',' ':'000000000000000'
};
function label(art,text,x,y,size,color) {
  [...text].forEach((ch,i)=>{
    [...font[ch]].forEach((bit,j)=>{
      if(bit==='1')art.rect(x+(i*4+j%3)*size,y+Math.floor(j/3)*size,size,size,color);
    });
  });
}

const lab=room();
const board=picture(1184,515);
const {rect:r}=board;
r(0,0,1184,515,'#202f38');
label(board,'QIMIA LAB',20,21,4,'#f4e8cf');
label(board,'CHARACTER STUDIES',20,51,2,'#b0c7b8');
label(board,'SAME WORLD SCALE',1034,49,2,'#b0c7b8');
for(const [i,k] of studies.entries()) {
  const x=20+i*292;
  const frames=['front','side','back','walk'].map(v=>character(k,v==='walk'?'side':v,v==='walk'));
  const sheet=picture(frames[0].width*4,frames[0].height);
  frames.forEach((frame,n)=>place(sheet,frame,frame.width*n,0,1));
  png(k.key+'-native',sheet);
  r(x,76,276,274,'#4c6260');
  place(board,lab,x,76,2);
  r(x+114,305,64,5,'#8da698');
  r(x+119,302,54,11,'#8da698');
  const zoom=48/k.ppu;
  place(board,frames[0],x+146-frames[0].width*zoom/2,307-frames[0].height*zoom,zoom);
  r(x,358,276,136,'#293c46');
  r(x,358,276,2,'#6e8f83');
  label(board,k.key.toUpperCase()+' '+k.name,x+10,370,2,'#f4e8cf');
  label(board,k.ppu+' PPU',x+217,370,2,'#b0c7b8');
  for(const [n,frame] of frames.entries()){
    const zoom=32/k.ppu;
    const pos=x+40+64*n;
    place(board,frame,pos-frame.width*zoom/2,469-frame.height*zoom,zoom);
    label(board,['FRONT','SIDE','BACK','WALK'][n],pos-[20,16,16,16][n],479,2,'#b0c7b8');
  }
}
png('character-comparison',board);

