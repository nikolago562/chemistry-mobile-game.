import { mkdirSync, writeFileSync } from 'node:fs';
import { deflateSync, crc32 } from 'node:zlib';

const dir = new URL('./', import.meta.url);
mkdirSync(dir, { recursive: true });
const ink = '#293a42', shade = '#445a60', teal = '#438b85', mint = '#92c4ab';
const cream = '#fff3d6', white = '#fffbe8', trim = '#b9a994', amber = '#e4a552';
const blue = '#70b0b7', deep = '#375b66', coral = '#dc8269', glass = '#d6eee1';

function png(name, canvas) {
  function chunk(type, data) {
    const body = Buffer.concat([Buffer.from(type), data]);
    const size = Buffer.alloc(4), checksum = Buffer.alloc(4);
    size.writeUInt32BE(data.length);
    checksum.writeUInt32BE(crc32(body));
    return Buffer.concat([size, body, checksum]);
  }
  const { width, height, pixels } = canvas;
  const header = Buffer.alloc(13);
  header.writeUInt32BE(width);
  header.writeUInt32BE(height, 4);
  header[8] = 8;
  header[9] = 6;
  const stride = width * 4;
  const rows = Buffer.alloc(height * (stride + 1));
  for (let y = 0; y < height; y++) pixels.copy(rows, y * (stride + 1) + 1, y * stride, (y + 1) * stride);
  writeFileSync(new URL(name + '.png', dir), Buffer.concat([
    Buffer.from([137,80,78,71,13,10,26,10]), chunk('IHDR', header),
    chunk('IDAT', deflateSync(rows)), chunk('IEND', Buffer.alloc(0))
  ]));
}

function canvas(width, height, scale = 1) {
  const pixels = Buffer.alloc(width * height * 4);
  const colors = new Map();
  function rect(x, y, w, h, color) {
    const left = Math.max(0, Math.round(x * scale));
    const right = Math.min(width, Math.round((x + w) * scale));
    if (left >= right) return;
    const top = Math.max(0, Math.round(y * scale));
    const bottom = Math.min(height, Math.round((y + h) * scale));
    if (!colors.has(color)) colors.set(color, Buffer.from(color.slice(1) + 'ff', 'hex'));
    for (let row = top; row < bottom; row++) pixels.fill(colors.get(color), (row * width + left) * 4, (row * width + right) * 4);
  }
  function polygon(points, color) {
    const rows = points.map(([, y]) => y);
    for (let iy = Math.floor(Math.min(...rows) * scale); iy < Math.round(Math.max(...rows) * scale); iy++) {
      const y = (iy + 0.5) / scale;
      const edges = [];
      for (let i = 0; i < points.length; i++) {
        const [ax, ay] = points[i], [bx, by] = points[(i + 1) % points.length];
        if ((ay > y) !== (by > y)) edges.push(ax + (y - ay) * (bx - ax) / (by - ay));
      }
      edges.sort((a, b) => a - b);
      for (let i = 0; i < edges.length; i += 2) rect(edges[i], iy / scale, edges[i + 1] - edges[i], 1 / scale, color);
    }
  }
  function shadow(x, y, w, color) {
    rect(x + 3, y, w - 6, 1, color);
    rect(x, y + 1, w, 2, color);
    rect(x + 3, y + 3, w - 6, 1, color);
  }
  return { width, height, pixels, rect, polygon, shadow, scale };
}

function student(c, x, y, teacher = false) {
  const { rect: r, polygon: p } = c;
  const box = (a,b,w,h,color) => r(x+a,y+b,w,h,color);
  const shape = (points,color) => p(points.map(([a,b]) => [x+a,y+b]),color);
  const hair = teacher ? '#5d454c' : '#3c3b49';
  const hairLight = teacher ? '#88626a' : '#5a5867';
  const skin = teacher ? '#d4926e' : '#b8795e';
  const top = teacher ? 0 : 3;
  const scarf = teacher ? coral : teal;
  shape([[7,19],[17,19],[20,23],[23,28],[23,31],[19,32],[19,35],[13,35],[12,32],[11,36],[5,36],[4,31],[1,31],[1,26]], ink);
  box(6,29,13,3,deep);
  box(6,33,4,2,shade);
  box(14,32,4,2,shade);
  shape([[7,21],[17,21],[20,24],[21,28],[18,29],[17,31],[6,31],[5,28],[3,29],[3,26]], cream);
  box(6,29,11,1,trim);
  box(8,23,3,5,white);
  box(15,26,3,2,trim);
  box(11,22,3,7,scarf);
  box(3,28,2,2,skin);
  box(20,28,2,2,skin);
  shape([[5,top+5],[8,top+1],[16,top+1],[20,top+4],[21,top+11],[20,19],[17,22],[8,22],[4,19],[3,top+10]],ink);
  shape([[6,top+5],[9,top+2],[16,top+2],[19,top+5],[20,top+9],[17,top+12],[5,top+12],[5,top+7]],hair);
  box(8,top+4,6,2,hairLight);
  shape([[8,top+10],[13,top+8],[17,top+11],[19,top+12],[19,18],[16,21],[9,21],[6,18],[6,top+13]],skin);
  box(9,17,1,2,ink);
  box(16,17,1,2,ink);
  box(11,19,3,1,'#915957');
  if (teacher) {
    box(7,15,11,1,ink);
    box(7,16,1,2,ink);
    box(11,16,1,2,ink);
    box(14,16,1,2,ink);
    box(18,16,1,2,ink);
    box(17,1,4,5,hair);
    box(19,0,3,3,hairLight);
  } else {
    box(6,11,3,5,hair);
    box(15,8,3,2,hairLight);
  }
  if (c.scale >= 1.5) box(10,24,0.7,0.7,white);
  if (c.scale >= 2) box(17,12,0.5,1,skin);
}

function flask(c,x,y,size,color = teal,filled = true) {
  const { rect: r, polygon: p } = c;
  const shape = (points,col) => p(points.map(([a,b]) => [x + size*a/12, y + size*b/12]),col);
  const box = (a,b,w,h,col) => r(x+size*a/12,y+size*b/12,size*w/12,size*h/12,col);
  shape([[3,0],[9,0],[9,2],[8,2],[8,5],[11,10],[11,11],[10,12],[2,12],[1,11],[1,10],[4,5],[4,2],[3,2]],ink);
  shape([[5,2],[7,2],[7,5],[10,10],[9,11],[3,11],[2,10],[5,5]],glass);
  if (filled) shape([[4,7.5],[8,7.5],[10,10],[9,11],[3,11],[2,10]],color);
  box(4,1,4,1,white);
  box(5,3,1,2,white);
  if (size >= 20 || c.scale > 1) {
    shape([[4.5,6],[5.1,6],[3.1,9.5],[2.6,9.5]],white);
    box(7.2,9,1,0.6,glass);
  }
}

function cabinet(c,x,y) {
  const { rect: r } = c;
  r(x,y,27,34,ink);
  r(x+1,y+1,25,3,cream);
  r(x+1,y+4,25,18,shade);
  r(x+3,y+6,21,14,deep);
  r(x+13,y+5,1,16,trim);
  r(x+4,y+12,19,1,trim);
  for (const [a,b,col] of [[5,8,mint],[9,9,amber],[16,7,coral],[19,8,blue],[6,15,cream],[17,15,amber]]) {
    r(x+a,y+b,3,4,col);
    r(x+a,y+b,3,1,cream);
  }
  r(x+1,y+23,25,8,'#9eb2a4');
  r(x+12,y+23,1,8,shade);
  r(x+8,y+25,2,1,ink);
  r(x+15,y+25,2,1,ink);
}

function workbench(c,x,y) {
  const { rect:r, polygon:p } = c;
  p([[x+4,y],[x+60,y],[x+64,y+11],[x+64,y+27],[x+61,y+27],[x+61,y+30],[x+56,y+30],[x+56,y+27],[x+8,y+27],[x+8,y+30],[x+3,y+30],[x+3,y+27],[x,y+27],[x,y+11]],ink);
  p([[x+5,y+1],[x+59,y+1],[x+63,y+11],[x+1,y+11]],cream);
  r(x+2,y+11,60,2,white);
  r(x+1,y+13,62,3,trim);
  r(x+2,y+17,18,8,'#9eb2a4');
  r(x+21,y+17,22,8,shade);
  r(x+44,y+17,18,8,'#9eb2a4');
  r(x+24,y+18,16,3,deep);
  r(x+9,y+19,5,1,ink);
  r(x+49,y+19,5,1,ink);
  if (c.scale >= 1.5) {
    r(x+2,y+24,18,0.7,'#788f83');
    r(x+44,y+24,18,0.7,'#788f83');
  }
}

function demonstrationIsland(c,x,y) {
  const { rect:r, polygon:p } = c;
  p([[x+5,y],[x+59,y],[x+64,y+11],[x+64,y+17],[x+60,y+17],[x+60,y+31],[x+55,y+31],[x+55,y+22],[x+9,y+22],[x+9,y+31],[x+4,y+31],[x+4,y+17],[x,y+17],[x,y+11]],ink);
  p([[x+6,y+1],[x+58,y+1],[x+63,y+11],[x+1,y+11]],cream);
  r(x+1,y+11,62,2,white);
  r(x+1,y+13,62,3,trim);
  r(x+6,y+17,2,12,shade);
  r(x+57,y+17,2,12,shade);
  r(x+9,y+17,46,4,deep);
  r(x+11,y+18,11,1,mint);
}

function modelStation(c,x,y) {
  const { rect:r, polygon:p } = c;
  p([[x+4,y],[x+59,y],[x+64,y+10],[x+64,y+17],[x+60,y+17],[x+60,y+27],[x+38,y+27],[x+38,y+20],[x+12,y+20],[x+12,y+27],[x+4,y+27],[x+4,y+17],[x,y+17],[x,y+10]],ink);
  p([[x+5,y+1],[x+58,y+1],[x+63,y+10],[x+1,y+10]],cream);
  r(x+1,y+10,62,2,white);
  r(x+1,y+12,62,4,trim);
  r(x+6,y+17,4,8,shade);
  r(x+39,y+17,19,8,'#9eb2a4');
  r(x+39,y+20,19,1,shade);
  r(x+47,y+18,4,1,ink);
  r(x+47,y+22,4,1,ink);
}

function sink(c,x,y) {
  const { rect:r } = c;
  r(x,y,21,8,trim);
  r(x+2,y+1,17,5,deep);
  r(x+4,y+2,13,3,blue);
  r(x+10,y-6,2,8,ink);
  r(x+11,y-6,5,2,cream);
  r(x+14,y-4,2,2,trim);
  r(x+14,y-1,1,2,blue);
}

function rack(c,x,y) {
  const { rect:r } = c;
  r(x,y+5,20,4,ink);
  r(x+1,y+5,18,1,trim);
  for (const [a, color] of [[3,mint],[7,blue],[11,amber],[15,coral]]) {
    r(x+a,y-3,3,10,ink);
    r(x+a+1,y-2,1,3,glass);
    r(x+a+1,y+1,1,4,color);
  }
  r(x+1,y+7,18,1,cream);
}

function window(c,x,y,w) {
  const { rect:r, polygon:p } = c;
  r(x,y,w,28,shade);
  r(x+2,y+2,w-4,22,blue);
  p([[x+4,y+19],[x+18,y+3],[x+27,y+3],[x+9,y+23]],'#a2c8c3');
  p([[x+w-26,y+23],[x+w-8,y+3],[x+w-4,y+3],[x+w-21,y+23]],'#a2c8c3');
  r(x+w/2-1,y+1,2,23,cream);
  r(x-2,y+24,w+4,4,trim);
  r(x-2,y+24,w+4,1,white);
}

function room(ppu) {
  const c = canvas(ppu*20,ppu*11.25,ppu/16);
  const { rect:r, polygon:p, shadow:s } = c;
  r(0,0,320,180,ink);
  r(7,6,306,53,'#97b2a6');
  r(7,7,306,3,'#b9c4ab');
  r(7,55,306,7,shade);
  r(8,61,304,113,'#abb9aa');
  for (let y=62; y<174; y+=14) {
    r(8,y,304,1,'#94a89c');
    for (let x=8+(y%3)*8; x<310; x+=22) r(x,y,1,14,'#94a89c');
  }
  p([[23,62],[76,62],[142,174],[80,174]],'#c3c8af');
  r(8,61,304,2,'#7f9990');
  r(8,174,304,2,shade);
  window(c,19,16,64);
  window(c,94,16,43);
  r(149,15,51,30,shade);
  r(151,17,47,26,deep);
  for (const [x,y,col] of [[156,21,cream],[164,21,cream],[181,21,mint],[189,21,amber],[156,29,blue],[164,29,blue],[173,29,coral],[181,29,mint],[189,29,amber],[156,37,blue],[164,37,blue],[173,37,coral],[181,37,mint],[189,37,amber]]) r(x,y,5,4,col);
  r(211,16,35,29,shade);
  r(213,18,31,25,cream);
  p([[220,35],[224,25],[232,29],[239,23],[241,25],[233,32],[225,28],[222,36]],teal);
  for (const [x,y] of [[220,33],[223,24],[231,28],[238,22]]) r(x,y,3,3,deep);
  r(263,15,33,47,ink);
  r(265,17,29,44,deep);
  r(268,20,23,18,blue);
  r(268,39,23,1,cream);
  r(269,21,21,2,glass);
  r(285,46,4,2,amber);
  r(269,60,21,2,cream);

  r(18,86,134,8,'#829c91');
  r(20,88,130,3,'#90a99d');
  r(20,58,131,10,shade);
  r(21,59,129,2,trim);
  r(79,68,14,8,cream);
  r(79,76,14,3,trim);
  s(15,89,74,'#859f93');
  workbench(c,19,61);
  sink(c,25,63);
  rack(c,56,63);
  s(89,89,69,'#859f93');
  workbench(c,90,61);
  flask(c,102,58,12,blue);
  flask(c,115,56,12,amber);
  r(133,60,13,8,shade);
  r(135,61,9,4,glass);
  r(139,62,3,1,teal);
  cabinet(c,281,67);
  cabinet(c,16,121);

  s(115,122,72,'#859f93');
  demonstrationIsland(c,119,94);
  r(122,100,53,3,deep);
  flask(c,140,87,12,teal);
  r(143,85,1,1,white);
  r(146,82,2,2,glass);
  r(155,97,12,3,ink);
  r(160,88,2,9,ink);
  r(161,90,6,1,trim);
  r(165,91,2,6,glass);
  s(212,111,72,'#859f93');
  modelStation(c,216,83);
  r(226,86,8,5,deep);
  r(229,79,2,9,ink);
  r(227,76,7,4,amber);
  r(251,90,12,2,shade);
  p([[253,86],[257,79],[265,84],[263,86],[258,82],[255,87]],ink);
  for (const [x,y,col] of [[250,84,blue],[255,77,cream],[263,81,coral]]) r(x,y,5,5,col);
  s(243,151,65,'#859f93');
  workbench(c,244,123);
  rack(c,249,125);
  flask(c,281,119,12,coral);

  s(94,131,22,'#859f93');
  student(c,92,97,true);
  s(163,164,23,'#859f93');
  student(c,162,130);
  r(145,172,62,8,shade);
  r(150,173,52,7,trim);
  r(154,174,44,3,cream);
  return c;
}

function mixer(ppu) {
  const c = canvas(ppu*20,ppu*11.25,ppu/16), { rect:r,polygon:p,shadow:s } = c;
  r(0,0,320,180,ink);
  r(8,11,304,106,deep);
  r(8,11,304,2,'#6b9d97');
  r(8,61,304,56,'#5d827f');
  for (let x=11;x<=305;x+=21) r(x,60,1,27,'#6b9289');
  r(8,87,304,29,cream);
  r(8,87,304,3,white);
  r(8,110,304,7,trim);
  r(8,115,304,2,shade);
  r(18,32,52,20,shade);
  r(20,34,48,16,ink);
  for (let i=0;i<5;i++) r(25+i*8,43-i,4,4,[blue,mint,cream,amber,coral][i]);

  s(134,100,53,trim);
  flask(c,132,40,57,teal);
  for (const [x,y,w] of [[148,88,3],[155,82,2],[169,89,2],[158,94,3],[164,77,2],[159,60,3],[157,49,2],[163,34,3],[156,27,2]]) {
    r(x,y,w,w,glass);
    if (c.scale>=1.5) r(x,y,0.7,0.7,white);
  }
  p([[158,43],[160,37],[163,37],[166,40],[170,39],[173,41],[173,46],[169,48],[159,47]],mint);
  r(161,40,6,2,white);
  r(166,44,5,1,cream);
  r(92,96,36,4,shade);
  r(94,94,32,2,ink);
  for (const [index,color] of [amber,blue,coral,mint].entries()) {
    const x=97+index*8;
    r(x,69,5,27,ink);
    r(x+1,71,3,23,glass);
    r(x+1,85-index*2,3,9+index*2,color);
    r(x-1,69,7,2,cream);
  }
  r(93,85,35,3,trim);
  r(210,96,36,6,shade);
  r(215,91,26,5,ink);
  r(221,83,14,8,deep);
  r(224,76,8,7,ink);
  r(225,79,6,1,cream);
  r(244,97,8,1,ink);
  r(251,94,2,4,ink);
  for (let i=0;i<6;i++) {
    const x=45+i*39, col=[blue,mint,amber,coral,cream,trim][i];
    r(x,123,34,18,i===0?deep:shade);
    r(x+2,125,30,1,i===0?blue:'#809794');
    if (i===0) {
      r(x+10,132,4,4,col);
      r(x+15,128,5,5,col);
      r(x+22,133,3,3,col);
    } else if(i===1) {
      r(x+11,130,4,6,blue); r(x+15,130,4,6,mint); r(x+19,130,4,6,coral);
    } else if(i===2) {
      r(x+16,128,2,8,col); r(x+14,134,6,3,col);
    } else if(i===3) {
      r(x+11,134,12,2,col); r(x+13,131,3,2,col); r(x+18,129,3,2,col);
    } else if(i===4) {
      r(x+11,133,13,2,col); r(x+16,129,3,3,col);
    } else r(x+12,132,10,2,col);
  }
  for (let i=0;i<6;i++) {
    const x=20+i*47;
    r(x,148,43,27,'#536d6b');
    flask(c,x+12,151,16,[blue,amber,coral,mint,cream,teal][i],i!==4);
    r(x+31,152,6,3,i===4?shade:cream);
  }
  return c;
}

function sprites(ppu) {
  const c = canvas(ppu*10, ppu*2.5, ppu/16);
  student(c,0,2);
  student(c,24,2,true);
  workbench(c,53,5);
  cabinet(c,121,2);
  flask(c,148,16,12);
  return c;
}

function blit(dest, source, x, y, zoom) {
  for (let sy=0;sy<source.height;sy++) {
    for (let sx=0;sx<source.width;sx++) {
      const start = (sy*source.width+sx)*4;
      if (!source.pixels[start+3]) continue;
      const color = '#' + source.pixels.toString('hex', start, start+3);
      dest.rect(x + sx*zoom,y + sy*zoom,zoom,zoom,color);
    }
  }
}

const numbers = {
  '1':['010','110','010','010','111'], '6':['111','100','111','101','111'],
  '2':['111','001','111','100','111'], '4':['101','101','111','001','001'],
  '3':['111','001','111','001','111'], 'P':['110','101','110','100','100'],
  'U':['101','101','101','101','111'], ' ':['000','000','000','000','000']
};
function label(c,value,x,y,size) {
  for (const [i,ch] of [...value].entries()) {
    for (const [row,line] of numbers[ch].entries()) {
      for (const [col,bit] of [...line].entries()) {
        if (bit==='1') c.rect(x+(i*4+col)*size,y+row*size,size,size,cream);
      }
    }
  }
}

const review = canvas(5820,2300);
const native = canvas(1000,128);
review.rect(0,0,5820,2300,'#202f37');
native.rect(0,0,1000,128,'#202f37');
for (const [i,ppu] of [16,24,32].entries()) {
  const overview=room(ppu), closeup=mixer(ppu), sheet=sprites(ppu);
  const x=12+i*1938, cropX=[22,232,534][i];
  png('room-'+ppu,overview);
  png('mixing-'+ppu,closeup);
  png('sprites-'+ppu,sheet);
  label(review,ppu+' PPU',x+48,25,9);
  label(native,ppu+' PPU',cropX,9,3);
  const zoom=96/ppu;
  blit(review,overview,x,96,zoom);
  blit(review,closeup,x,1192,zoom);
  blit(native,sheet,cropX,36,1);
}
png('comparison',review);
png('native-sprite-crops',native);

