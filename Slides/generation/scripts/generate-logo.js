// Generates assets/BikeShopManager_Logo.png in the same style as ST_DataLogger.png
// Usage (from Slides/generation): node scripts/generate-logo.js . assets/BikeShopManager_Logo.png
const path = require('path');
const sharp = require(path.resolve(process.argv[2] || '.', 'node_modules/sharp'));
const out = process.argv[3] || 'assets/BikeShopManager_Logo.png';
const K='#000', Y='#FEE97D', YD='#FEDE2D', B='#8795DE', G='#D7D0D6', GD='#B8ADB7', M='#8B8B8B', W='#FFFFFF';

// Tablet (management software)
const board = `
  <rect x="84" y="37.6" width="12" height="3" rx="1.2" fill="${M}" stroke="${K}" stroke-width="1.2"/>
  <rect x="19" y="39" width="86" height="116" rx="10" fill="#45454F" stroke="${K}" stroke-width="2.6"/>
  <path d="M 24 60 L 24 49 Q 24 44 29 44 L 44 44" fill="none" stroke="${W}" stroke-width="1.5" stroke-linecap="round" opacity="0.55"/>
  <rect x="26.5" y="50" width="71" height="94" rx="2" fill="${W}" stroke="${K}" stroke-width="1.6"/>
  <circle cx="62" cy="44.6" r="1.7" fill="${B}" stroke="${K}" stroke-width="0.9"/>`;

// Bar chart
const bars = [[36,10],[48,16],[60,22],[72,29]].map(([x,h]) =>
  `<rect x="${x}" y="${100-h}" width="8" height="${h}" rx="1.2" fill="${Y}" stroke="${K}" stroke-width="1.6"/>` +
  `<path d="M ${x+2.2} ${100-h+3} L ${x+2.2} ${97}" stroke="${W}" stroke-width="1" stroke-linecap="round"/>`).join('');
const chart = `<path d="M 33 101.5 L 88 101.5" stroke="${K}" stroke-width="1.8" stroke-linecap="round"/>${bars}
  <polyline points="40,82 52,74 64,68 75,58.5" fill="none" stroke="${B}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
  <path d="M 70 58.5 L 76 57.5 L 75.5 63.5" fill="none" stroke="${B}" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>`;

// Checklist lines
const check = (y) => `<rect x="34" y="${y-3.5}" width="7" height="7" rx="1.5" fill="${W}" stroke="${K}" stroke-width="1.4"/>
  <path d="M 35.5 ${y} L 37.3 ${y+2} L 40.5 ${y-2}" fill="none" stroke="${K}" stroke-width="1.4" stroke-linecap="round" stroke-linejoin="round"/>
  <path d="M 45 ${y} L 66 ${y}" stroke="${M}" stroke-width="2" stroke-linecap="round"/>`;
const list = check(113) + check(124) + check(135);

// Bike wheel (cycle shop)
const cx = 98, cy = 140, R = 27;
let spokes = '';
for (let a = 0; a < 360; a += 22.5) {
  const r = a * Math.PI / 180;
  spokes += `<line x1="${cx}" y1="${cy}" x2="${(cx + 20.5*Math.cos(r)).toFixed(2)}" y2="${(cy + 20.5*Math.sin(r)).toFixed(2)}" stroke="${M}" stroke-width="0.9"/>`;
}
const wheel = `
  <circle cx="${cx}" cy="${cy}" r="${R+4.5}" fill="${W}"/>
  <circle cx="${cx}" cy="${cy}" r="${R}" fill="${W}" stroke="${K}" stroke-width="7.5"/>
  <circle cx="${cx}" cy="${cy}" r="${R-4.3}" fill="none" stroke="${G}" stroke-width="2.4"/>
  <circle cx="${cx}" cy="${cy}" r="${R-5.6}" fill="none" stroke="${K}" stroke-width="1"/>
  ${spokes}
  <path d="M ${cx-21} ${cy-13} A ${R} ${R} 0 0 1 ${cx-8} ${cy-25}" fill="none" stroke="${W}" stroke-width="1.8" stroke-linecap="round" opacity="0.8"/>
  <circle cx="${cx}" cy="${cy}" r="6.5" fill="${Y}" stroke="${K}" stroke-width="2"/>
  <circle cx="${cx}" cy="${cy}" r="2.2" fill="${B}" stroke="${K}" stroke-width="1.2"/>
  <circle cx="${cx-2.6}" cy="${cy-2.6}" r="1" fill="${W}"/>`;

// Price tag hanging from the wheel rim
const tag = `
  <path d="M 81.7 156.3 Q 79 170 68.2 175.2" fill="none" stroke="${K}" stroke-width="1.3" stroke-linecap="round"/>
  <g transform="translate(72,172) rotate(-40)">
    <path d="M 0 0 L -7 -7.5 L -27 -7.5 Q -29 -7.5 -29 -5.5 L -29 5.5 Q -29 7.5 -27 7.5 L -7 7.5 Z" fill="${Y}" stroke="${K}" stroke-width="1.8" stroke-linejoin="round"/>
    <path d="M -26 -4.5 L -11 -4.5" stroke="${W}" stroke-width="1" stroke-linecap="round"/>
    <circle cx="-5" cy="0" r="1.8" fill="${W}" stroke="${K}" stroke-width="1.2"/>
    <text x="-17.5" y="3.6" font-family="Arial, Helvetica, sans-serif" font-weight="bold" font-size="10.5" text-anchor="middle" fill="${K}">€</text>
  </g>
  <circle cx="81.7" cy="156.3" r="1.2" fill="${K}"/>`;

const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="560" height="828" viewBox="0 0 140 207">
<rect width="140" height="207" fill="#fff"/>
<g transform="translate(-4,0)">${board}${chart}${list}${wheel}${tag}</g>
</svg>`;
sharp(Buffer.from(svg)).resize(140, 207).flatten({ background: '#fff' }).removeAlpha().png().toFile(out)
  .then(i => console.log(out, i.width + 'x' + i.height));
