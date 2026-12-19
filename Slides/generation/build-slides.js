// Generates the presentation deck using the frontend "Cobalt" palette (Frontend/src/app/presentation/styles/tokens).
//
// Usage (from the Slides/generation/ folder) :
//   npm install          (once)
//   npm run build        -> ../export/BikeShopManager-Presentation.pptx
//   node build-slides.js other-name.pptx   (written to ../export/ too)
const path = require("path");
const pptxgen = require("pptxgenjs");
const React = require("react");
const ReactDOMServer = require("react-dom/server");
const sharp = require("sharp");
const { FaBicycle, FaVrCardboard, FaReact, FaGraduationCap, FaCashRegister, FaGlobeEurope, FaEuroSign, FaWrench,
  FaStore, FaCheckCircle, FaArrowRight, FaTools, FaMapMarkerAlt, FaPuzzlePiece,
  FaDesktop, FaScroll, FaExchangeAlt, FaVial, FaClone,
  FaDatabase, FaLock, FaKey, FaUserShield, FaCookieBite,
  FaEye, FaMousePointer, FaExclamationTriangle, FaPlay, FaMountain, FaRoute, FaSitemap,
  FaTag, FaPercent, FaBox, FaBarcode, FaWarehouse, FaLayerGroup } = require("react-icons/fa");
// Writes the palette into the deck's theme (pptxgenjs only writes Office's default colors).
const { SiAngular, SiDotnet, SiOpenbao, SiDocker } = require("react-icons/si");
const { applyTheme } = require("./scripts/apply_theme.js");

const EXPORT_DIR = path.resolve(__dirname, "..", "export");
const OUT = path.resolve(EXPORT_DIR, process.argv[2] || "BikeShopManager-Presentation.pptx");

// Palette "Cobalt" : the values of Frontend/src/app/presentation/styles/tokens/_colors.scss.
// The only place where color values are written (the brand colors of the logos aside, see BRAND).
const PALETTE = {
  white: "FFFFFF",
  neutral50: "FAFAF9", neutral100: "F5F5F4", neutral200: "E7E5E4", neutral500: "78716C", neutral600: "57534E", neutral900: "1C1917",
  cobalt100: "DBEAFE", cobalt700: "1D4ED8", cobalt800: "1E40AF", cobalt900: "1E3A8A",
  orange700: "C2410C", green700: "15803D", red700: "B91C1C",
};
const THEME = {
  name: "BikeShopManager Cobalt",
  headFontFace: "Sora",
  bodyFontFace: "Sora",
  colors: {
    dk1: PALETTE.neutral900, // text
    lt1: PALETTE.white, // surface
    dk2: PALETTE.cobalt900, // nav bar
    lt2: PALETTE.neutral50, // page background
    accent1: PALETTE.cobalt700, // primary
    accent2: PALETTE.orange700, // accent : icons only (no meaning, as $color-accent in the frontend)
    accent3: PALETTE.cobalt100, // primary tint
    accent4: PALETTE.neutral600, // muted text
    accent5: PALETTE.neutral200, // borders
    accent6: PALETTE.green700, // success
    hlink: PALETTE.cobalt700,
    folHlink: PALETTE.cobalt800,
  },
};
// Colors outside the 12 theme slots, named after their role in the frontend
const COLOR = {
  textSoft: PALETTE.neutral500,   // discreet text : slide name in the part header, legend numbers
  surfaceAlt: PALETTE.neutral100, // alternate rows, Logging frame
  borderStrong: PALETTE.neutral500, // dashed border of the Logging frame
  error: PALETTE.red700,          // expected error (slide 9)
};
// Icons are drawn by sharp from an SVG : they take a CSS color
const hex = (color) => `#${color}`;

// Type scale (points), named like the frontend sizes ($text-xs ... $text-xl) : 10 pt at least, for the projector.
// Pairs title / detail : 24 / 16 in the large cards, 16 / 12 in the cards, 12 / 11 in the small boxes and chips
// (12 / 10 in the chips of slide 9, for the width of "GlobalExceptionHandler").
const TYPE = { xs: 10, sm: 11, base: 12, md: 14, lg: 16, xl: 20, xxl: 24, title: 30, display: 40 };

// Small uppercase label (part header, "CIBLE", "OBJECTIF", frame labels...) : one style for the whole deck,
// only the color changes. Usage : { ...LABEL, color }
const LABEL = { fontSize: TYPE.xs, bold: true, charSpacing: 1 };

// Corner radius, like the frontend ($radius-lg for panels and tables, $radius-md for smaller elements, $radius-pill) :
// lg for what sits on the slide background (cards, panels, tables, frames, bands), md for what sits inside another block.
// The elements of a same component keep the same radius (the browser box of slide 7, the chips of slide 9).
const RADIUS = { lg: 0.15, md: 0.08, pill: 0.5 };

// Layout of the content slides : the content starts below the title and ends above the footer,
// and the blocks that sit on the slide background are 0.3 apart.
const CONTENT = { top: 1.5, bottom: 4.9, gap: 0.3 };

// Technology logos (slides 7, 11, 12) : true = each brand's own color, false = Cobalt palette (cobalt-700)
const BRAND_LOGOS = false;
const BRAND = { angular: "DD0031", dotnet: "512BD4", sqlServer: "CC2927", openbao: "1C1917", docker: "2496ED", scripts: "C2410C" };
const logoColor = (brand) => hex(BRAND_LOGOS ? brand : PALETTE.cobalt700);

async function icon(Comp, color = hex(PALETTE.white), size = 512) {
  const svg = ReactDOMServer.renderToStaticMarkup(React.createElement(Comp, { color, size }));
  const buf = await sharp(Buffer.from(svg)).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}

// Width in inches of a text in Sora, rendered by sharp then trimmed (cached : the same texts come back)
const widths = new Map();
async function textWidth(text, fontSize, bold = false) {
  const key = `${fontSize}|${bold}|${text}`;
  if (!widths.has(key)) {
    const dpi = 300, esc = text.replace(/&/g, "&amp;").replace(/</g, "&lt;");
    const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="4000" height="300"><rect width="4000" height="300" fill="white"/>` +
      `<text x="20" y="200" font-family="${THEME.bodyFontFace}" font-weight="${bold ? "bold" : "normal"}" font-size="${fontSize / 72 * dpi}" xml:space="preserve">${esc}</text></svg>`;
    const { info } = await sharp(Buffer.from(svg)).trim().toBuffer({ resolveWithObject: true });
    widths.set(key, info.width / dpi);
  }
  return widths.get(key);
}

// Square crop centered on the face, cut into a circle (PNG with transparency).
async function roundPhoto(file, size = 600) {
  const mask = Buffer.from(`<svg width="${size}" height="${size}"><circle cx="${size / 2}" cy="${size / 2}" r="${size / 2}"/></svg>`);
  const buf = await sharp(file).extract({ left: 190, top: 20, width: 640, height: 640 }).resize(size, size)
    .composite([{ input: mask, blend: "dest-in" }]).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}

(async () => {
  const pres = new pptxgen();
  pres.layout = "LAYOUT_16x9"; // 10 x 5.625 in
  pres.title = "Bike Shop Manager - Projet de fin de formation";
  pres.author = "Jonathan Lefebvre";
  pres.theme = { headFontFace: THEME.headFontFace, bodyFontFace: THEME.bodyFontFace };
  const C = pres.SchemeColor;

  // ---- Layouts ---------------------------------------------------------
  // Title layout : text aligned left on the navigation bar color.
  pres.defineSlideMaster({
    title: "TITLE_DARK_LEFT",
    background: { color: C.text2 },
    objects: [
      { placeholder: { options: { name: "title", type: "title", x: 2.15, y: 1.5, w: 7.0, h: 0.75,
          fontSize: TYPE.display, bold: true, color: C.background1, align: "left", valign: "middle", margin: 0 }, text: "Titre" } },
      { placeholder: { options: { name: "body", type: "body", x: 2.15, y: 2.25, w: 7.0, h: 0.45,
          fontSize: TYPE.xl, color: C.accent3, align: "left", valign: "top", margin: 0 }, text: "Sous-titre" } },
      { placeholder: { options: { name: "author", type: "body", x: 0.9, y: 3.25, w: 8.2, h: 0.35,
          fontSize: TYPE.base, color: C.background1, align: "left", valign: "top", margin: 0 }, text: "Auteur" } },
    ],
  });

  pres.defineSlideMaster({
    title: "CONTENT_LIGHT",
    background: { color: C.background2 },
    margin: [0.5, 0.6, 0.5, 0.6],
    objects: [
      { placeholder: { options: { name: "kicker", type: "body", x: 0.6, y: 0.35, w: 8.8, h: 0.24,
          ...LABEL, color: C.accent4, margin: 0 }, text: "Partie" } },
      { placeholder: { options: { name: "title", type: "title", x: 0.6, y: 0.72, w: 8.8, h: 0.65,
          fontSize: TYPE.title, bold: true, color: C.text1, align: "center", valign: "top", margin: 0 }, text: "Titre" } },
    ],
    slideNumber: { x: 8.9, y: 5.17, w: 0.5, h: 0.3, fontSize: TYPE.xs, color: C.accent4, align: "right", margin: 0 },
  });
  // Parts of the talk : the kicker of each content slide
  const PARTS = ["1 · QUI SUIS-JE ?", "2 · LE SUJET", "3 · STACK ET ARCHITECTURE", "4 · DÉMO ET CODE", "CONCLUSION"];
  // The kicker reads "part · slide name" (the slide name is left out on the single slide of part 1)
  const contentSlide = (partIndex, sectionTitle, slideName) => {
    const sl = pres.addSlide({ masterName: "CONTENT_LIGHT", sectionTitle });
    // Grays of the frontend : the part in neutral-600 (muted text), the slide name in neutral-500 (COLOR.textSoft)
    sl.addText(slideName
      ? [{ text: `${PARTS[partIndex]} · ` }, { text: slideName.toUpperCase(), options: { color: COLOR.textSoft } }]
      : PARTS[partIndex], { placeholder: "kicker" });
    return sl;
  };

  // Pill (badge) : one style for the whole deck, like the badges of the frontend (pill radius, small text,
  // heavier than the body : medium in the app, bold here as PowerPoint has no medium weight).
  // Only the colors change. The width is the text measured in Sora bold (installed font) plus the same padding on each side.
  const PILL = { h: 0.32, fontSize: TYPE.sm, padX: 0.2 };
  const pillWidth = async (text) => 2 * PILL.padX + await textWidth(text, PILL.fontSize, true);
  const pill = async (sl, text, { x, y, w, fill, color, objectName }) =>
    sl.addText(text, { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: RADIUS.pill, x, y, w: w ?? await pillWidth(text), h: PILL.h,
      fill: { color: fill }, color, fontSize: PILL.fontSize, bold: true, align: "center", valign: "middle",
      margin: 0, isTextBox: true, objectName });
  // Title slides : the GitHub address just below the name (same left edge), smaller and softer than the name line
  // (light cobalt, the address more transparent) ; the pills below it move down by the same height (TITLE_PILL_SHIFT)
  const TITLE_GITHUB_Y = 3.55, TITLE_PILL_SHIFT = TITLE_GITHUB_Y - 3.25;
  const githubLine = (sl) => sl.addText([
    { text: "GitHub", options: { fontSize: TYPE.sm, bold: true, color: C.accent3 } },
    { text: "  -  ", options: { fontSize: TYPE.sm, color: C.accent3, transparency: 35 } },
    { text: "github.com/JonathanLefebvre-Pro/TFT_BikeShopManager", options: { fontSize: TYPE.sm, color: C.accent3, transparency: 35 } },
  ], { x: 0.9, y: TITLE_GITHUB_Y, w: 8.2, h: 0.35, valign: "top", margin: 0, isTextBox: true,
    objectName: "github-link", altText: "Adresse du dépôt GitHub du projet" });

  // Dark band (navigation bar color) : an icon in light cobalt, then a LABEL in light cobalt and the content in white.
  // RADIUS.lg on the slide background, RADIUS.md inside a panel ; the icon has the same margin on its left as above and below it.
  // The tall band of slide 5 gets a larger icon and text. Returns the box where the text goes.
  const BAND = { gap: 0.15 };
  const iconBand = async (sl, box, Icon, altText, objectName, { fill, iconColor, radius }) => {
    sl.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...box, rectRadius: radius, fill: { color: fill },
      line: { type: "none" }, objectName });
    const size = box.h >= 1 ? 0.5 : 0.26, pad = (box.h - size) / 2;
    sl.addImage({ data: await icon(Icon, iconColor), x: box.x + pad, y: box.y + pad, w: size, h: size,
      altText, objectName: `${objectName}-icon` });
    const x = box.x + pad + size + BAND.gap;
    return { x, y: box.y, w: box.x + box.w - pad - x, h: box.h };
  };
  const darkBand = (sl, box, Icon, altText, objectName, radius = RADIUS.lg) =>
    iconBand(sl, box, Icon, altText, objectName, { fill: C.text2, iconColor: hex(PALETTE.cobalt100), radius });
  // Light banner : same layout as the dark band, in light cobalt with the icon and the text (13 pt) in cobalt
  const TINT_TEXT = { fontSize: TYPE.base, color: C.accent1 };
  const tintBand = (sl, box, Icon, altText, objectName, radius = RADIUS.lg) =>
    iconBand(sl, box, Icon, altText, objectName, { fill: C.accent3, iconColor: hex(PALETTE.cobalt700), radius });

  // Orange icon circle (the icons of the frontend are orange) : two sizes, the icon at half the diameter
  const CIRCLE = { lg: 0.7, sm: 0.5 };
  const iconCircle = async (sl, Icon, x, y, size, altText, objectName, fill = C.accent2) => {
    sl.addShape(pres.shapes.OVAL, { x, y, w: size, h: size, fill: { color: fill }, line: { type: "none" },
      objectName: `${objectName}-circle` });
    sl.addImage({ data: await icon(Icon), x: x + size / 4, y: y + size / 4, w: size / 2, h: size / 2,
      altText, objectName: `${objectName}-icon` });
  };

  // Three cards in a row (slides 3 and 4) : the icon on the left of the title, the detail below.
  // Returns the card's box and where its body starts, for extra content (the countries of slide 3).
  const CARD3 = { gap: 0.3, y: CONTENT.top, h: 2.55, pad: 0.25 };
  CARD3.w = (8.8 - 2 * CARD3.gap) / 3;
  const titleCard = async (sl, item, i, prefix, { y = CARD3.y, h = CARD3.h } = {}) => {
    const { w, pad } = CARD3, x = 0.6 + i * (w + CARD3.gap);
    const headY = y + 0.3, bodyY = y + 1.0, name = `${prefix}-${i + 1}`;
    sl.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: RADIUS.lg,
      fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: name });
    await iconCircle(sl, item.icon, x + pad, headY, CIRCLE.sm, item.title, name);
    const titleX = x + pad + CIRCLE.sm + 0.15;
    // Room for 2 lines (the problems of slide 3), centered on the icon : a 1-line title stays at the same place
    const titleH = 0.7;
    // The title goes up to 0.1 from the card edge (not pad) : "génériques" (1.61 in at 20 pt) on 1 line
    sl.addText(item.title, { x: titleX, y: headY + (CIRCLE.sm - titleH) / 2, w: x + w - 0.1 - titleX, h: titleH, fontSize: TYPE.xl, bold: true,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `${name}-title` });
    if (item.detail) {
      sl.addText(item.detail, { x: x + pad, y: bodyY, w: w - 2 * pad, h: 0.6, fontSize: TYPE.lg,
        color: C.accent4, valign: "top", margin: 0, isTextBox: true, objectName: `${name}-detail` });
    }
    return { x, y, w, h, pad, bodyY };
  };

  // Light cobalt chip (keyword + detail), as on slides 11 and 12
  const CHIP = { title: { fontSize: TYPE.base, bold: true, color: C.accent1 }, detail: { fontSize: TYPE.sm, color: C.text1 }, pad: 0.1 };
  const chipText = (title, detail) => [
    { text: title, options: { ...CHIP.title, breakLine: true } },
    { text: detail, options: CHIP.detail },
  ];

  // Header of a panel : technology logo and name, as on slides 11 and 12. y is the top of the header line.
  const PANEL_HEAD = { logo: 0.3, gap: 0.12, h: 0.36, fontSize: TYPE.md };
  const panelHeader = async (sl, x, y, w, Logo, color, title, objectName) => {
    sl.addImage({ data: await icon(Logo, color), x, y: y + (PANEL_HEAD.h - PANEL_HEAD.logo) / 2, w: PANEL_HEAD.logo,
      h: PANEL_HEAD.logo, altText: `Logo ${title}`, objectName: `${objectName}-logo` });
    const tx = x + PANEL_HEAD.logo + PANEL_HEAD.gap;
    sl.addText(title, { x: tx, y, w: x + w - tx, h: PANEL_HEAD.h, fontSize: PANEL_HEAD.fontSize, bold: true,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `${objectName}-title` });
  };
  // Label above the content, for the bands with a text content
  const bandText = (sl, tb, label, content, objectName, fontSize = TYPE.md) => sl.addText([
    { text: label, options: { ...LABEL, color: C.accent3, breakLine: true } },
    { text: content, options: { fontSize, bold: true, color: C.background1 } },
  ], { ...tb, valign: "middle", margin: 0, isTextBox: true, objectName });

  // ---- Slide 1 : title -------------------------------------------------
  pres.addSection({ title: "Introduction" });
  const s1 = pres.addSlide({ masterName: "TITLE_DARK_LEFT", sectionTitle: "Introduction" });
  // Touches of the secondary colors : the orange of the active menu entry behind the icon,
  // and the training in a light cobalt pill (like the role badge of the profile page)
  s1.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.9, y: 1.6, w: 1.0, h: 1.0, rectRadius: RADIUS.lg,
    fill: { color: C.accent2 }, line: { type: "none" }, objectName: "brand-square" });
  s1.addImage({ data: await icon(FaBicycle), x: 1.1, y: 1.8, w: 0.6, h: 0.6,
    altText: "Icône de vélo", objectName: "brand-icon" });
  s1.addText("Bike Shop Manager", { placeholder: "title" });
  s1.addText("Gestion commerciale pour magasins de vélos", { placeholder: "body" });
  // Subtle short separator, centered between the logo and subtitle (bottom ~2.6in) and the top of the name (~3.3in)
  s1.addShape(pres.shapes.LINE, { x: 0.9, y: 2.95, w: 1.0, h: 0, line: { color: C.accent1, width: 1.25 },
    objectName: "separator" });
  s1.addText([
    { text: "Jonathan Lefebvre", options: { fontSize: TYPE.md, bold: true } },
    { text: "  -  Projet de fin de formation", options: { fontSize: TYPE.md, color: C.accent3 } },
  ], { placeholder: "author" });
  githubLine(s1);
  await pill(s1, "Technofutur TIC  ·  .NET Cloud Computing", { x: 0.9, y: 3.88 + TITLE_PILL_SHIFT - PILL.h / 2,
    fill: C.accent3, color: C.accent1, objectName: "training-pill" });
  // The dates of the training, in the same pill just below
  await pill(s1, "Juillet à décembre 2026", { x: 0.9, y: 3.88 + TITLE_PILL_SHIFT + PILL.h / 2 + 0.1,
    fill: C.accent3, color: C.accent1, objectName: "training-dates-pill" });
  s1.addNotes("Bonjour, je m'appelle Jonathan Lefebvre et je vais vous présenter Bike Shop Manager, un logiciel de gestion commerciale pensé pour les magasins de vélos.");

  // ---- Slide 2 : parcours ---------------------------------------------
  pres.addSection({ title: "1 · Qui suis-je ?" });
  const s2 = contentSlide(0, "1 · Qui suis-je ?");
  s2.addText("Mon parcours", { placeholder: "title" });

  // Profile card (same look as the employee profile summary of the app)
  const card = { x: 0.6, y: 1.5, w: 2.55, h: 3.4 };
  s2.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...card, rectRadius: RADIUS.lg, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "profile-card" });
  const ph = 1.2;
  s2.addImage({ data: await roundPhoto(path.join(__dirname, "assets", "photo-profil.jpg")),
    x: card.x + (card.w - ph) / 2, y: card.y + 0.25, w: ph, h: ph,
    altText: "Photo de Jonathan Lefebvre", objectName: "photo" });
  const cardText = (text, dy, h, opts, name) => s2.addText(text, { x: card.x + 0.15, y: card.y + dy, w: card.w - 0.3, h,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: name, ...opts });
  cardText("Jonathan Lefebvre", 1.58, 0.35, { fontSize: TYPE.lg, bold: true, color: C.text1 }, "name");
  cardText("Développeur full-stack", 1.93, 0.27, { fontSize: TYPE.base, color: C.text1 }, "role");
  cardText("39 ans  ·  Belgique", 2.2, 0.27, { fontSize: TYPE.sm, color: C.accent4 }, "age");
  const roleW = await pillWidth(".NET · Angular");
  await pill(s2, ".NET · Angular", { x: card.x + (card.w - roleW) / 2, y: card.y + 2.77 - PILL.h / 2,
    fill: C.accent3, color: C.accent1, objectName: "role-badge" });
  cardText("www.jonathanlefebvre.dev", 3.03, 0.25, { fontSize: TYPE.xs, color: C.accent1, underline: { style: "sng" },
    hyperlink: { url: "https://www.jonathanlefebvre.dev" } }, "website");

  // Timeline : dots on a vertical line, the current step highlighted in the primary color
  const steps = [
    { icon: FaVrCardboard, label: "2015 – 2022", title: "Développeur XR et jeux vidéo",
      detail: "Unity (C#) · Unreal (C++) · VR, AR, mobile" },
    { icon: FaBicycle, label: "2022 – 2026", title: "Mécanicien et vendeur cycle",
      detail: "Formation IFAPME · Decathlon · Graines de Vélo" },
    { icon: FaReact, label: "2024 – 2026", title: "Retour au code",
      detail: "BikeSpecSheet · SuspTune · 2 Portfolios (Dev/Meca)" },
    { icon: FaGraduationCap, label: "2026  ·  AUJOURD'HUI", title: "Formation .NET Cloud Computing",
      detail: "Technofutur TIC · Bike Shop Manager", current: true },
  ];
  const lx = card.x + card.w + CONTENT.gap + 0.15, rowH = 0.85, dot = CIRCLE.sm;
  const rowY = (i) => card.y + i * rowH;
  const last = steps.length - 1;
  s2.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: lx - 0.15, y: rowY(last) + 0.03, w: 9.4 - (lx - 0.15), h: rowH - 0.06,
    rectRadius: RADIUS.lg, fill: { color: C.accent3 }, line: { type: "none" }, objectName: "step-current-bg" });
  s2.addShape(pres.shapes.LINE, { x: lx + dot / 2, y: rowY(0) + rowH / 2, w: 0, h: last * rowH,
    line: { color: C.accent5, width: 2 }, objectName: "timeline-line" });
  for (let i = 0; i < steps.length; i++) {
    const st = steps[i];
    const ry = rowY(i);
    await iconCircle(s2, st.icon, lx, ry + (rowH - dot) / 2, dot, st.title, `step-${i + 1}`,
      st.current ? C.accent1 : C.accent2);
    s2.addText([
      { text: st.label, options: { ...LABEL, color: st.current ? C.accent1 : C.accent2, breakLine: true } },
      { text: st.title, options: { fontSize: TYPE.lg, bold: true, color: C.text1, breakLine: true } },
      { text: st.detail, options: { fontSize: TYPE.base, color: C.accent4 } },
    ], { x: lx + 0.75, y: ry + 0.04, w: 9.4 - (lx + 0.75) - 0.1, h: rowH - 0.08, valign: "middle", margin: 0,
      isTextBox: true, objectName: `step-${i + 1}-text` });
  }

  s2.addNotes(
    "J'ai 39 ans et je suis développeur depuis 2015 : pendant sept ans, j'ai réalisé des applications en réalité virtuelle et augmentée, " +
    "puis des jeux mobiles et multijoueurs, sur Unity en C# et Unreal Engine en C++. " +
    "En 2022, j'ai fait une pause dans ma carrière pour me former au métier du cycle à l'IFAPME, " +
    "puis j'ai travaillé comme mécanicien et vendeur, chez Decathlon et chez Graines de Vélo. " +
    "Depuis un an et demi, je suis revenu au monde du développement par les applications web, en React et TypeScript, avec Supabase ou Firebase : " +
    "pour Graines de Vélo, une application qui crée les fiches signalétiques des vélos avec leurs spécificités techniques et les exporte en PDF ; " +
    "SuspTune, une application de gestion des réglages de suspensions ; mon portfolio de développeur et mon portfolio de mécanicien. " +
    "J'aime créer des outils utiles et je m'intéresse beaucoup à l'architecture logicielle. " +
    "Pour revenir pleinement au développement, j'avais besoin d'une formation pour me remettre à jour : " +
    "c'est la formation .NET Cloud Computing chez Technofutur TIC, et ce projet en est l'aboutissement. " +
    "Bike Shop Manager réunit ces deux parcours : le métier du vélo et le développement logiciel."
  );


  // ---- Slide 3 : le problème ------------------------------------------
  pres.addSection({ title: "2 · Le sujet" });
  const s3 = contentSlide(1, "2 · Le sujet");
  s3.addText("Les problèmes", { placeholder: "title" });

  const problems = [
    { icon: FaCashRegister, title: "Outils\ngénériques", detail: "Pas spécialisés" },
    { icon: FaGlobeEurope, title: "Offre\nétrangère", countries: true },
    { icon: FaEuroSign, title: "Coûts\nélevés", detail: "Petits budgets" },
  ];
  // Schematic map in the "Offre étrangère" card : the tiles are staggered like the countries (NL north-east, FR south-west)
  const countries = [
    { code: "NL", detail: "Cycle Software", dx: 0.1 },
    { code: "BE", detail: "Aucun acteur belge", dx: 0.05, target: true },
    { code: "FR", detail: "Shifter · Lokki", dx: 0 },
  ];
  const tGap = 0.08, th = 0.38, badge = 0.28, tMaxDx = 0.1;
  for (let i = 0; i < problems.length; i++) {
    const pb = problems[i];
    const { x: px, w: pw, pad, bodyY } = await titleCard(s3, pb, i, "problem");
    if (pb.countries) {
      const tw = pw - 2 * pad - tMaxDx;
      for (let k = 0; k < countries.length; k++) {
        const ct = countries[k];
        const tx = px + pad + ct.dx, ty = bodyY + k * (th + tGap);
        s3.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: tx, y: ty, w: tw, h: th, rectRadius: RADIUS.md,
          fill: { color: ct.target ? C.accent1 : C.background1 }, line: ct.target ? { type: "none" } : { color: C.accent5, width: 1 },
          objectName: `country-${ct.code}` });
        s3.addText(ct.code, { shape: pres.shapes.OVAL, x: tx + 0.08, y: ty + (th - badge) / 2, w: badge, h: badge,
          fill: { color: ct.target ? C.background1 : C.accent5 }, color: ct.target ? C.accent1 : C.text1,
          fontSize: TYPE.xs, bold: true, align: "center", valign: "middle", margin: 0, wrap: false, isTextBox: true,
          objectName: `country-${ct.code}-badge` }); // no wrap : the text area of an oval is narrower than the oval
        s3.addText(ct.detail, { x: tx + 0.08 + badge + 0.1, y: ty, w: tw - (0.08 + badge + 0.1) - 0.08, h: th,
          fontSize: TYPE.sm, bold: !!ct.target, color: ct.target ? C.background1 : C.text1, valign: "middle", margin: 0,
          isTextBox: true, objectName: `country-${ct.code}-text` });
      }
    }
  }

  // Field observation : links the problem to the background shown on slide 2
  const by = 4.3, bh = 0.6;
  const fieldText = await tintBand(s3, { x: 0.6, y: by, w: 8.8, h: bh }, FaWrench, "Clé de mécanicien", "field-banner");
  s3.addText("Constaté sur le terrain", { ...fieldText, ...TINT_TEXT, bold: true, valign: "middle", margin: 0,
    isTextBox: true, objectName: "field-text" });

  s3.addNotes(
    "L'idée vient de mon expérience de mécanicien et vendeur : j'ai travaillé avec plusieurs logiciels de gestion commerciale, " +
    "et certains n'étaient pas du tout adaptés au métier du cycle. J'y vois trois problèmes. " +
    "D'abord, les logiciels retail généralistes ne connaissent pas ce métier : même adaptés au vélo, comme Lightspeed ou Odoo, " +
    "ils restent des outils génériques. Il faut une suite d'outils dédiée à ses besoins spécifiques. " +
    "Ensuite, les acteurs spécialisés sont rares et étrangers : ils sont pensés d'abord pour leur pays d'origine, pas pour les spécificités belges : " +
    "les réglementations, le marché, les assurances ou la sécurité changent d'un pays à l'autre. " +
    "Enfin, les petits magasins n'ont pas le budget pour une solution sur mesure."
  );

  // ---- Slide 4 : la solution -------------------------------------------
  const s4 = contentSlide(1, "2 · Le sujet");
  s4.addText("Les solutions", { placeholder: "title" });

  // Three strengths, in the same cards as slide 3. Each one answers a problem
  // of slide 3, in the same order : Outils génériques -> Spécialisé, Offre étrangère -> Belge, Coûts élevés -> Modulaire.
  const assets = [
    { icon: FaTools, title: "Spécialisé", detail: "Né d'une expérience terrain" },
    { icon: FaMapMarkerAlt, title: "Belge", detail: "Pensé pour la Belgique" },
    { icon: FaPuzzlePiece, title: "Modulaire", detail: "À la carte" },
  ];
  // Reminder of the problems of slide 3 (muted, gray icon) above the solutions, an arrow from each problem to its solution
  const problemReminders = [
    { icon: FaCashRegister, title: "Outils génériques" }, { icon: FaGlobeEurope, title: "Offre étrangère" }, { icon: FaEuroSign, title: "Coûts élevés" },
  ];
  const rmH = 0.55, rmIcon = 0.35, arrowGap = 0.08, cardY = CONTENT.top + rmH + 0.8;
  for (let i = 0; i < assets.length; i++) {
    const rm = problemReminders[i], x = 0.6 + i * (CARD3.w + CARD3.gap), name = `reminder-${i + 1}`;
    s4.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: CONTENT.top, w: CARD3.w, h: rmH, rectRadius: RADIUS.md,
      fill: { color: C.background2 }, line: { color: C.accent5, width: 1 }, objectName: name });
    await iconCircle(s4, rm.icon, x + CARD3.pad, CONTENT.top + (rmH - rmIcon) / 2, rmIcon, rm.title, name, C.accent4);
    const textX = x + CARD3.pad + rmIcon + 0.15;
    s4.addText(rm.title, { x: textX, y: CONTENT.top, w: x + CARD3.w - 0.1 - textX, h: rmH, fontSize: TYPE.md, // 0.1 : "Outils génériques" on 1 line
      bold: true, color: C.accent4, valign: "middle", margin: 0, isTextBox: true, objectName: `${name}-title` });
    const ax = x + CARD3.w / 2, ay = CONTENT.top + rmH + arrowGap;
    s4.addShape(pres.shapes.LINE, { x: ax, y: ay, w: 0, h: cardY - arrowGap - ay, objectName: `arrow-${i + 1}`,
      line: { color: C.accent1, width: 1.5, endArrowType: "triangle" } });
    await titleCard(s4, assets[i], i, "asset", { y: cardY, h: CONTENT.bottom - cardY });
  }

  s4.addNotes(
    "L'objectif est de développer un logiciel métier, modulaire, adapté aux besoins de chaque magasin de vélos. " +
    "Ses trois atouts répondent aux trois problèmes que je viens de présenter. " +
    "Face aux outils génériques, la spécialisation : les outils sont conçus par quelqu'un qui a une expérience professionnelle du domaine, " +
    "et qui connaît ses contraintes métier, financières, organisationnelles et techniques. " +
    "Face aux acteurs étrangers, une solution belge, pensée dès le départ pour les spécificités de notre marché. " +
    "Face au coût, la modularité, et une tarification qui suit cette logique : un nouveau magasin démarre à petit prix, " +
    "et un plus grand magasin ajoute les modules dont il a besoin. " +
    "Enfin, la solution est multiplateforme : elle fonctionne sur téléphone et tablette, sur PC Windows, Mac ou Linux, " +
    "et sur tout système qui dispose d'un navigateur et d'une connexion internet."
  );

  // ---- Slide 5 : marché et cible --------------------------------------
  const s5 = contentSlide(1, "2 · Le sujet");
  s5.addText("Cible", { placeholder: "title" });

  // Target card
  const tc = { x: 0.6, y: CONTENT.top, w: 8.8, h: CONTENT.bottom - CONTENT.top }, tp = 0.3;
  s5.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...tc, rectRadius: RADIUS.lg, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "target-card" });
  await iconCircle(s5, FaStore, tc.x + tp, tc.y + 0.6 - CIRCLE.sm / 2, CIRCLE.sm, "Magasin", "target");
  // No "CIBLE" label : the title already says it
  s5.addText("Magasins de vélos", { x: tc.x + tp + CIRCLE.sm + 0.2, y: tc.y + 0.25, w: tc.w - 2 * tp - CIRCLE.sm - 0.2, h: 0.7,
    fontSize: TYPE.lg, bold: true, color: C.text1, valign: "middle", margin: 0,
    isTextBox: true, objectName: "target-title" });
  const criteria = ["Indépendants", "De petite à moyenne taille", "En Belgique"];
  const checkIcon = await icon(FaCheckCircle, hex(PALETTE.cobalt700));
  for (let i = 0; i < criteria.length; i++) {
    const cy = tc.y + 1.2 + i * 0.45;
    s5.addImage({ data: checkIcon, x: tc.x + tp, y: cy + 0.08, w: 0.24, h: 0.24,
      altText: "Critère", objectName: `criterion-${i + 1}-icon` });
    s5.addText(criteria[i], { x: tc.x + tp + 0.4, y: cy, w: tc.w - 2 * tp - 0.4, h: 0.4, fontSize: TYPE.md,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `criterion-${i + 1}` });
  }
  const ny = tc.y + 2.6;
  const nextText = await tintBand(s5, { x: tc.x + tp, y: ny, w: tc.w - 2 * tp, h: 0.5 }, FaArrowRight, "Ensuite",
    "next-target", RADIUS.md);
  s5.addText([
    { text: "Ensuite : ", options: { bold: true } },
    { text: "chaînes de magasins" },
  ], { ...nextText, ...TINT_TEXT, valign: "middle", margin: 0, isTextBox: true, objectName: "next-target-text" });

  s5.addNotes(
    "Les logiciels spécialisés existent, mais chez nos voisins : Cycle Software aux Pays-Bas, Shifter et Lokki en France. " +
    "Cycle Software et Shifter sont déjà présents en Belgique, tout comme des solutions généralistes adaptées au vélo : " +
    "Lightspeed, un acteur canadien très présent chez nous, et Odoo. " +
    "Mais aucun acteur spécialisé n'est belge, ni conçu d'abord pour notre marché : Shifter, par exemple, est construit autour de la certification de caisse française NF525. " +
    "Quant à Lokki, c'est surtout un logiciel de location, avec la caisse et l'atelier en modules optionnels. " +
    "Bike Shop Manager vise donc les magasins de vélos indépendants, de petite à moyenne taille, en Belgique. " +
    "Une évolution est prévue ensuite pour les grandes chaînes de magasins, qui ont besoin de certains services personnalisés."
  );

  // ---- Slide 6 : les fonctionnalités ------------------------------------
  const s6 = contentSlide(1, "2 · Le sujet");
  s6.addText("Les fonctionnalités", { placeholder: "title" });

  // Roadmap : one column per status
  const roadmap = [
    { label: "Réalisé", color: C.accent6, items: ["Authentification", "Gestion de la clientèle", "Gestion des employés", "Gestion des rôles"] },
    { label: "En cours", color: C.accent1, items: [{ text: "Gestion du stock",
      sub: ["Articles", "Vélos (modèles et unités)", "Marques", "Emplacements", "Taux de TVA", "Catégories"] }] },
    { label: "Prévu", term: "MT", color: C.text2, items: ["Devis", "Commandes", "Acomptes", "Paiements", "Factures", "Livraisons", "Vente comptoir"] },
    { label: "Prévu", term: "LT", color: C.accent4, items: ["Inventaire", "Leasing", "Affichettes techniques", "Assurances", "Locations"] },
  ];
  const rGap = CONTENT.gap, rw = (8.8 - 3 * rGap) / 4, ry = 1.5, rh = 3.4;
  for (let i = 0; i < roadmap.length; i++) {
    const col = roadmap[i];
    const rx = 0.6 + i * (rw + rGap);
    s6.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: rx, y: ry, w: rw, h: rh, rectRadius: RADIUS.lg,
      fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: `roadmap-${i + 1}` });
    // Status pill, like the "Active" / "Inactive" statuses of the frontend tables
    await pill(s6, col.label, { x: rx + 0.2, y: ry + 0.35 - PILL.h / 2, fill: col.color, color: C.background1,
      objectName: `roadmap-${i + 1}-status` });
    // The horizon of a planned column (MT : medium term, LT : long term), in small gray text on the right of its pill
    if (col.term) {
      const tx = rx + 0.2 + await pillWidth(col.label) + 0.12;
      s6.addText(col.term, { x: tx, y: ry + 0.35 - PILL.h / 2, w: rx + rw - 0.2 - tx, h: PILL.h, fontSize: TYPE.sm, color: C.accent4,
        valign: "middle", margin: 0, isTextBox: true, objectName: `roadmap-${i + 1}-term` });
    }
    // An item is a text, or { text, sub } for an item detailed in sub-points (smaller, with a dash)
    const lines = col.items.flatMap((it) => typeof it === "string"
      ? [{ text: it, options: { bullet: { indent: 12 }, paraSpaceAfter: 6 } }]
      : [{ text: it.text, options: { bullet: { indent: 12 }, paraSpaceAfter: 3 } },
        ...it.sub.map((t) => ({ text: t, options: { bullet: { characterCode: "2013", indent: 10 }, indentLevel: 1,
          fontSize: TYPE.base, color: C.accent4, paraSpaceAfter: 3 } }))]);
    lines.forEach((l, k) => { l.options.breakLine = k < lines.length - 1; });
    s6.addText(lines,
      { x: rx + 0.2, y: ry + 0.9, w: rw - 0.25, h: rh - 1.05, fontSize: 13, color: C.text1, valign: "top",
        margin: 0, isTextBox: true, objectName: `roadmap-${i + 1}-items` });
  }

  s6.addNotes(
    "Aujourd'hui, les fondations sont en place : l'authentification, la gestion de la clientèle, et la gestion des employés et des rôles. " +
    "La gestion du stock est en cours. " +
    "Ensuite, à moyen terme (MT), vient le flux de vente : les devis, les commandes, les acomptes et les paiements, puis les factures et les bons de livraison, " +
    "ainsi que la vente comptoir. " +
    "À long terme (LT) : l'inventaire par comptage physique, le leasing de vélos, " +
    "un système de création d'affichettes avec les détails techniques des vélos, un vrai plus pour la vente, " +
    "les assurances, les locations, les entrepôts, " +
    "et enfin la gestion des chaînes de magasins."
  );

  // ---- Slide 7 : vue d'ensemble ------------------------------------------
  {
  pres.addSection({ title: "3 · Stack et architecture" });
  const s7 = contentSlide(2, "3 · Stack et architecture");
  s7.addText("Vue d'ensemble", { placeholder: "title" });

  // Compose frame : everything inside runs on the same Docker network
  const cf = { x: 2.1, y: CONTENT.top, w: 7.3, h: CONTENT.bottom - CONTENT.top };
  s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...cf, rectRadius: RADIUS.lg, fill: { color: C.accent3, transparency: 50 },
    line: { color: C.accent1, width: 1.25, dashType: "dash" }, objectName: "compose-frame" });
  s7.addImage({ data: await icon(SiDocker, logoColor(BRAND.docker)), x: cf.x + 0.25, y: cf.y + 0.14, w: 0.28, h: 0.28,
    altText: "Logo Docker", objectName: "compose-logo" });
  s7.addText("DOCKER COMPOSE · RÉSEAU PRIVÉ", { x: cf.x + 0.63, y: cf.y + 0.1, w: 4, h: 0.36, ...LABEL,
    color: C.accent1, valign: "middle", margin: 0, isTextBox: true, objectName: "compose-label" });

  // Boxes : [column, row] in a 3 x 2 grid inside the frame, plus the browser outside
  const bw = 1.95, bh = 1.05, colX = [2.35, 4.8, 7.25], rowY = [2.05, 3.65];
  const boxes = [
    { id: "client", col: 0, row: 0, name: "Client", port: "8080", sub: "Angular · Nginx",
      logos: [[SiAngular, logoColor(BRAND.angular)]] },
    { id: "api", col: 1, row: 0, name: "API", port: "7105", sub: ".NET 10 · Dapper", logos: [[SiDotnet, logoColor(BRAND.dotnet)]] },
    { id: "db", col: 2, row: 0, name: "Base de données", sub: "SQL Server (1433)", w: bw - 0.2, logos: [[FaDatabase, logoColor(BRAND.sqlServer)]] },
    { id: "vault", col: 1, row: 1, name: "Vault", port: "8200", sub: "OpenBao · secrets", logos: [[SiOpenbao, logoColor(BRAND.openbao)]] },
    { id: "dbinit", col: 2, row: 1, name: "Initialisation", sub: "Scripts SQL", logos: [[FaScroll, logoColor(BRAND.scripts)]] },
  ];
  const box = (b, x, y, extra = {}) => {
    s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: bw, h: bh, rectRadius: RADIUS.md, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `box-${b.id}`, ...extra });
  };
  for (const b of boxes) {
    const x = colX[b.col], y = rowY[b.row];
    box(b, x, y);
    for (let k = 0; k < b.logos.length; k++) {
      const [Logo, color] = b.logos[k];
      s7.addImage({ data: await icon(Logo, color), x: x + 0.15 + k * 0.45, y: y + 0.14, w: 0.34, h: 0.34,
        altText: `Logo ${b.sub.split(" · ")[k] || b.name}`, objectName: `box-${b.id}-logo-${k + 1}` });
    }
    s7.addText([
      { text: b.name, options: { fontSize: TYPE.base, bold: true, color: C.text1, breakLine: !b.port } },
      ...(b.port ? [{ text: ` (${b.port})`, options: { fontSize: TYPE.sm, color: C.accent4, breakLine: true } }] : []),
      { text: b.sub, options: { fontSize: TYPE.sm, color: C.accent4 } },
    ], { x: x + 0.15, y: y + 0.55, w: b.w ?? bw - 0.25, h: 0.45, valign: "middle", margin: 0,
      isTextBox: true, objectName: `box-${b.id}-text` });
  }

  // Outside the frame : the browser, the only entry point
  const ox = 0.6, ow = 1.2;
  s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: ox, y: rowY[0], w: ow, h: bh, rectRadius: RADIUS.md,
    fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: "box-browser" });
  s7.addImage({ data: await icon(FaDesktop, hex(PALETTE.cobalt700)), x: ox + (ow - 0.34) / 2, y: rowY[0] + 0.16, w: 0.34, h: 0.34,
    altText: "Navigateur", objectName: "box-browser-icon" });
  s7.addText("Navigateur", { x: ox, y: rowY[0] + 0.58, w: ow, h: 0.3, fontSize: TYPE.base, bold: true, color: C.text1,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "box-browser-text" });
  // A property of the whole stack : gray pill (like the "Inactive" status) in the frame header
  const noApiW = await pillWidth("Pas encore d'API externe");
  await pill(s7, "Pas encore d'API externe", { x: cf.x + cf.w - 0.25 - noApiW, y: cf.y + 0.11,
    fill: C.accent4, color: C.background1, objectName: "no-external-api" });

  // Arrows
  const arrow = (x, y, w, h, name, both = true) => s7.addShape(pres.shapes.LINE, { x, y, w, h, objectName: name,
    line: { color: C.accent1, width: 1.5, endArrowType: "triangle", ...(both ? { beginArrowType: "triangle" } : {}) } });
  const midY = rowY[0] + bh / 2;
  arrow(ox + ow + 0.05, midY, colX[0] - (ox + ow) - 0.1, 0, "arrow-browser-client");
  arrow(colX[0] + bw + 0.05, midY, colX[1] - colX[0] - bw - 0.1, 0, "arrow-client-api");
  s7.addText("HTTPS", { x: colX[0] + bw, y: midY - 0.24, w: colX[1] - colX[0] - bw, h: 0.2, fontSize: 8,
    color: C.accent4, align: "center", margin: 0, isTextBox: true, objectName: "arrow-client-api-label" });
  arrow(colX[1] + bw + 0.05, midY, colX[2] - colX[1] - bw - 0.1, 0, "arrow-api-db");
  arrow(colX[1] + bw / 2, rowY[0] + bh + 0.05, 0, rowY[1] - rowY[0] - bh - 0.1, "arrow-api-vault");
  // DB Init runs the scripts on the database, then stops : one-way arrow, upwards
  s7.addShape(pres.shapes.LINE, { x: colX[2] + bw / 2, y: rowY[0] + bh + 0.05, w: 0, h: rowY[1] - rowY[0] - bh - 0.1,
    objectName: "arrow-dbinit-db", line: { color: C.accent1, width: 1.5, beginArrowType: "triangle" } });

  s7.addNotes(
    "Toute l'application tourne dans des conteneurs Docker, orchestrés par un fichier Compose principal, sur un réseau privé. " +
    "Le navigateur ne voit qu'un seul point d'entrée : le client, sur le port 8080. " +
    "C'est Angular, servi par Nginx en production, et Nginx relaie les appels /api vers l'API. " +
    "L'API est en .NET 10 avec ASP.NET Core, servie en HTTPS avec son propre certificat, et elle accède à SQL Server via Dapper. " +
    "Les secrets, comme la chaîne de connexion, sont stockés dans un vault OpenBao. " +
    "Un conteneur d'initialisation exécute les scripts SQL : il configure la base, et les autres conteneurs attendent qu'elle soit prête. " +
    "Enfin, l'application n'utilise pas encore d'API externe : aucune dépendance à un service tiers pour l'instant. " +
    "Cela changera sans doute avec certaines fonctionnalités prévues, par exemple PayPal pour les paiements."
  );
  }

  // ---- Slide 8 : Clean Architecture -------------------------------------
  {
  const s8 = contentSlide(2, "3 · Stack et architecture");
  s8.addText("Clean Architecture", { placeholder: "title" });

  // Concentric diagram : Domain at the center, AppCore around it, and the outer ring cut in two halves at the same level,
  // WebApi / Presentation (top) and Infrastructure (bottom), both depending on AppCore. Dependencies point towards the center.
  // Each layer carries a number (1 at the center), explained by a numbered legend on the left.
  // The legend, diagram and arguments are centered together.
  const legW = 1.75, legGap = 0.35, d = 2.8, argGap = 0.5;
  const lx = 1.03, ox = lx + legW + legGap, oy = 1.6;
  const R = d / 2, rApp = 0.93, rDom = 0.47;
  const cx = ox + d / 2, cy = oy + d / 2;
  const layerNumber = (n, x, y, color, name) => s8.addText(String(n), { x: x - 0.2, y: y - 0.14, w: 0.4, h: 0.28,
    fontSize: TYPE.base, bold: true, color, align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: name });
  // Outer halves (block arcs, angles clockwise from 3 o'clock), without border. The light cobalt half, drawn last,
  // is outlined in the slide background, which separates the two halves.
  const halves = [
    { n: 4, angles: [180, 0], fill: C.background1, line: { type: "none" }, text: C.text1, side: -1 },
    { n: 3, angles: [0, 180], fill: C.accent3, line: { color: C.background2, width: 2.5 }, text: C.accent1, side: 1 },
  ];
  for (const hf of halves) {
    s8.addShape(pres.shapes.BLOCK_ARC, { x: cx - R, y: cy - R, w: 2 * R, h: 2 * R, angleRange: hf.angles,
      arcThicknessRatio: (R - rApp) / R, fill: { color: hf.fill }, line: hf.line, objectName: `ring-${hf.n}` });
    layerNumber(hf.n, cx, cy + hf.side * (R + rApp) / 2, hf.text, `ring-${hf.n}-number`);
  }
  // AppCore ring and Domain center
  s8.addShape(pres.shapes.OVAL, { x: cx - rApp, y: cy - rApp, w: 2 * rApp, h: 2 * rApp, fill: { color: C.accent1 },
    line: { type: "none" }, objectName: "ring-2" });
  layerNumber(2, cx, cy - (rApp + rDom) / 2, C.background1, "ring-2-number");
  s8.addShape(pres.shapes.OVAL, { x: cx - rDom, y: cy - rDom, w: 2 * rDom, h: 2 * rDom, fill: { color: C.text2 },
    line: { type: "none" }, objectName: "ring-1" });
  layerNumber(1, cx, cy, C.background1, "ring-1-number");
  // Numbered legend (1 = Domain at the center), vertically centered on the diagram
  const legend = [
    { name: "Domain", h: 0.3 }, { name: "AppCore", h: 0.3 }, { name: "Infrastructure", h: 0.3 },
    { name: [{ text: "WebApi (back)", options: { breakLine: true } }, { text: "Presentation (front)" }], h: 0.6 },
  ];
  const legRowGap = 0.12;
  let legY = cy - (legend.reduce((t, l) => t + l.h, 0) + legRowGap * (legend.length - 1)) / 2;
  legend.forEach((lg, i) => {
    // Names aligned on the right (towards the diagram), subtle number after them
    s8.addText(lg.name, { x: lx - 0.2, y: legY, w: legW - 0.05, h: lg.h, fontSize: TYPE.sm, color: C.accent4,
      align: "right", valign: "middle", margin: 0, isTextBox: true, objectName: `legend-${i + 1}-name` });
    s8.addText(String(i + 1), { x: lx + legW - 0.2, y: legY, w: 0.2, h: lg.h, fontSize: TYPE.xs, color: COLOR.textSoft,
      align: "right", valign: "middle", margin: 0, isTextBox: true, objectName: `legend-${i + 1}-number` });
    legY += lg.h + legRowGap;
  });
  s8.addText("Dépendances vers le centre", { x: ox, y: oy + d + 0.08, w: d, h: 0.3, fontSize: TYPE.sm, color: C.accent4,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "dependency-rule" });

  // Three arguments, in a wider column
  const args = [
    { icon: FaExchangeAlt, title: "Flexibilité", detail: "Infrastructure remplaçable" },
    { icon: FaVial, title: "Testabilité", detail: "Tests par couche" },
    { icon: FaClone, title: "Même logique", detail: "Back et front" },
  ];
  const gx = ox + d + argGap, gw = 2.7, gh = 0.95, gc = CIRCLE.sm;
  for (let i = 0; i < args.length; i++) {
    const ag = args[i], gy = 1.75 + i * gh;
    await iconCircle(s8, ag.icon, gx, gy + 0.375 - gc / 2, gc, ag.title, `arg-${i + 1}`);
    s8.addText([
      { text: ag.title, options: { fontSize: TYPE.lg, bold: true, color: C.text1, breakLine: true } },
      { text: ag.detail, options: { fontSize: TYPE.base, color: C.accent4 } },
    ], { x: gx + gc + 0.25, y: gy, w: gw - gc - 0.25, h: 0.75, valign: "middle", margin: 0,
      isTextBox: true, objectName: `arg-${i + 1}-text` });
  }

  s8.addNotes(
    "Le backend suit la Clean Architecture : Domain, puis AppCore, Infrastructure et WebApi. " +
    "Les dépendances pointent toujours vers le centre : le Domain, qui contient les entités, ne dépend de rien. " +
    "AppCore contient les cas d'utilisation et les interfaces, Infrastructure les implémentations, comme les repositories Dapper, " +
    "et WebApi les contrôleurs, les DTO, les mappers et les validateurs. " +
    "Cela apporte trois avantages. La flexibilité : le métier ne connaît ni la base de données ni le framework, " +
    "et AppCore ne contient que des interfaces. Changer de base de données ou de librairie se fait donc principalement dans l'Infrastructure. " +
    "La testabilité : chaque couche a son projet de tests, avec xUnit, coverlet et des fakes. " +
    "Et la même logique des deux côtés : le frontend reprend les mêmes couches. " +
    "Domain pour les entités, AppCore pour les abstractions des repositories, les DTO, les enums et les pipes, " +
    "Infrastructure pour les guards, les intercepteurs et les services, et Presentation pour les pages, les composants, les formulaires et les styles."
  );
  }

  // ---- Slide 9 : le cycle d'une requête ----------------------------------
  {
  const s9 = contentSlide(2, "3 · Stack et architecture");
  s9.addText("Le cycle d'une requête", { placeholder: "title" });

  // Snake layout : row 1 left to right, row 2 (inside the decorators) right to left, row 3 the outcome
  const colX = [0.95, 3.05, 5.15, 7.25], cw = 1.8, ch = 0.55;
  const r1 = 1.5, r2 = 3.0, r3 = 4.25;
  const chip = (id, col, y, name, sub, style = {}) => {
    const x = colX[col];
    s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: cw, h: ch, rectRadius: RADIUS.md,
      fill: { color: style.fill || C.background1 }, line: style.line || { color: C.accent5, width: 1 },
      objectName: `chip-${id}` });
    s9.addText([
      { text: name, options: { fontSize: TYPE.base, bold: true, color: style.text || C.text1, breakLine: true } },
      { text: sub, options: { fontSize: TYPE.xs, color: style.sub || C.accent4 } },
    ], { x: x + 0.02, y, w: cw - 0.04, h: ch, align: "center", valign: "middle", margin: 0,
      isTextBox: true, objectName: `chip-${id}-text` });
  };
  const line = (x, y, w, h, name, opts = {}) => s9.addShape(pres.shapes.LINE, { x, y, w, h, objectName: name,
    line: { color: C.accent1, width: 1.5, endArrowType: "triangle", ...opts } });
  // Horizontal arrow between two columns ; reverse = pointing left
  const hArrow = (from, to, y, name) => {
    const left = Math.min(from, to), x = colX[left] + cw + 0.06, w = colX[left + 1] - colX[left] - cw - 0.12;
    if (from < to) line(x, y + ch / 2, w, 0, name);
    else s9.addShape(pres.shapes.LINE, { x, y: y + ch / 2, w, h: 0, objectName: name,
      line: { color: C.accent1, width: 1.5, beginArrowType: "triangle" } });
  };

  // Decorators : Logging ( Transactional ( Dispatcher ) ). Logging frame styled like the Compose frame (slide 7), in neutral gray
  // (neutral-100 background, neutral-500 border : orange is kept for the icons only)
  s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.6, y: 2.3, w: 8.8, h: 1.6, rectRadius: RADIUS.lg,
    fill: { color: COLOR.surfaceAlt }, line: { color: COLOR.borderStrong, width: 1.25, dashType: "dash" }, objectName: "deco-logging" });
  s9.addText("LOGGING", { x: 0.8, y: 2.33, w: 1.1, h: 0.27, ...LABEL, color: C.accent4,
    valign: "middle", margin: 0, isTextBox: true, objectName: "deco-logging-label" });
  s9.addText("Logging(Transactional(Dispatcher))", { x: 2.0, y: 2.33, w: 4.0, h: 0.27, fontSize: TYPE.xs, bold: true,
    fontFace: "Consolas", color: C.accent1, align: "left", valign: "middle", margin: 0, isTextBox: true,
    objectName: "deco-signature" });
  s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.8, y: 2.65, w: 8.4, h: 1.1, rectRadius: RADIUS.md,
    fill: { color: C.accent3 }, line: { color: C.accent1, width: 1.25 }, objectName: "deco-transactional" });
  s9.addText("TRANSACTIONAL", { x: 1.0, y: 2.69, w: 2, h: 0.24, ...LABEL, color: C.accent1,
    valign: "middle", margin: 0, isTextBox: true, objectName: "deco-transactional-label" });

  // Row 1 : WebApi side
  chip("request", 0, r1, "Requête HTTP", "depuis Angular", { fill: C.text2, line: { type: "none" }, text: C.background1, sub: C.accent3 });
  chip("controller", 1, r1, "Controller", "WebApi");
  chip("dto-validator", 2, r1, "Validateur DTO", "FluentValidation");
  chip("mapper", 3, r1, "Mapper", "DTO → entité");
  for (let i = 0; i < 3; i++) hArrow(i, i + 1, r1, `arrow-r1-${i + 1}`);
  line(colX[3] + cw / 2, r1 + ch + 0.06, 0, r2 - r1 - ch - 0.12, "arrow-into-dispatcher");

  // Row 2 : inside the transaction, right to left
  chip("dispatcher", 3, r2, "Dispatcher", "CQS maison", { fill: C.accent1, line: { type: "none" }, text: C.background1, sub: C.accent3 });
  chip("handler", 2, r2, "Handler", "AppCore");
  chip("entity-validator", 1, r2, "Validateur", "entité · asynchrone");
  chip("repository", 0, r2, "Repository", "Dapper · SQL");
  for (let i = 3; i > 0; i--) hArrow(i, i - 1, r2, `arrow-r2-${4 - i}`);
  line(colX[0] + cw / 2, r2 + ch + 0.06, 0, r3 - r2 - ch - 0.12, "arrow-out");

  // Row 3 : the outcome
  chip("result", 0, r3, "Result", "typé");
  hArrow(0, 1, r3, "arrow-r3-1");
  chip("success", 1, r3, "Succès", "200 + DTO", { line: { color: C.accent6, width: 1.25 }, text: C.accent6 });
  s9.addText("ou", { x: colX[1] + cw, y: r3, w: colX[2] - colX[1] - cw, h: ch, fontSize: TYPE.sm, color: C.accent4,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "outcome-or" });
  // Expected error in red, as $color-error in the frontend
  chip("failure", 2, r3, "Erreur attendue", "ProblemDetails", { line: { color: COLOR.error, width: 1.25 }, text: COLOR.error });
  chip("unexpected", 3, r3, "Imprévu", "GlobalExceptionHandler", { line: { color: C.accent4, width: 1, dashType: "dash" } });

  s9.addNotes(
    "Chaque requête suit le même chemin. Le contrôleur reçoit le DTO, le validateur FluentValidation le vérifie, " +
    "puis un mapper manuel le convertit en entité. Le dispatcher, un CQS fait maison, envoie la commande ou la requête au bon handler. " +
    "Le handler applique les règles métier et valide l'entité de façon asynchrone, puis appelle le repository, qui exécute le SQL via Dapper. " +
    "Le dispatcher est décoré deux fois : Logging autour de Transactional autour du Dispatcher. " +
    "Transactional ouvre la connexion et gère le commit et le rollback via le DbSession. " +
    "Logging journalise les exceptions capturées dans le Result, une fois la transaction terminée. " +
    "Le handler renvoie un Result typé : en cas de succès, le contrôleur renvoie le DTO ; en cas d'erreur attendue, un ProblemDetails. " +
    "Les erreurs imprévues lèvent une exception, attrapée par le GlobalExceptionHandler, qui renvoie lui aussi un ProblemDetails."
  );
  }

  // ---- Slide 10 : mes choix backend -------------------------------------
  {
  const s10 = contentSlide(2, "3 · Stack et architecture");
  s10.addText("Backend : le contrôle avant tout", { placeholder: "title" });

  // Data table, styled like the tables of the frontend : rounded frame, gray header,
  // striped rows, the rejected alternative in a gray pill (like the "Inactive" status)
  const choices = [
    { name: "Dapper", instead: "EF Core",
      reason: "SQL maîtrisé · Performance" },
    { name: "Dispatcher maison", instead: "MediatR",
      reason: "Gratuit · Compris de l'intérieur" },
    { name: "Mappers manuels", instead: "AutoMapper",
      reason: "Gratuit · Erreurs à la compilation" },
    { name: "FluentValidation", instead: "DataAnnotations",
      reason: "Règles séparées · Asynchrone" },
  ];
  // Columns spread so the gaps between them are even, now that the reasons are short
  const tb = { x: 0.6, y: 1.5, w: 8.8 }, headH = 0.45, rowH = 0.7, pad = 0.18;
  const cols = [{ label: "Choix", x: tb.x + pad, w: 2.0 }, { label: "Alternative à", x: 3.43, w: 1.75 },
    { label: "Pourquoi ?", x: 5.83, w: tb.x + tb.w - pad - 5.83 }];
  const tbH = headH + choices.length * rowH;
  s10.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...tb, h: tbH, rectRadius: RADIUS.lg, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "table-frame" });
  s10.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: tb.x, y: tb.y, w: tb.w, h: headH, rectRadius: RADIUS.lg,
    fill: { color: C.accent5 }, line: { type: "none" }, objectName: "table-header" });
  s10.addShape(pres.shapes.RECTANGLE, { x: tb.x, y: tb.y + headH / 2, w: tb.w, h: headH / 2,
    fill: { color: C.accent5 }, line: { type: "none" }, objectName: "table-header-bottom" });
  cols.forEach((c, k) => s10.addText(c.label, { x: c.x, y: tb.y, w: c.w, h: headH, fontSize: TYPE.base, bold: true,
    color: C.accent4, valign: "middle", margin: 0, isTextBox: true, objectName: `table-header-${k + 1}` }));
  for (let i = 0; i < choices.length; i++) {
    const c = choices[i], y = tb.y + headH + i * rowH;
    if (i % 2 === 1) s10.addShape(pres.shapes.RECTANGLE, { x: tb.x + 0.01, y, w: tb.w - 0.02, h: rowH,
      fill: { color: COLOR.surfaceAlt }, line: { type: "none" }, objectName: `table-row-${i + 1}-stripe` });
    s10.addText(c.name, { x: cols[0].x, y, w: cols[0].w, h: rowH, fontSize: TYPE.md, bold: true, color: C.text1,
      valign: "middle", margin: 0, isTextBox: true, objectName: `table-row-${i + 1}-choice` });
    await pill(s10, c.instead, { x: cols[1].x, y: y + (rowH - PILL.h) / 2, fill: C.accent4, color: C.background1,
      objectName: `table-row-${i + 1}-instead` });
    s10.addText(c.reason, { x: cols[2].x, y, w: cols[2].w, h: rowH, fontSize: TYPE.base, color: C.text1,
      valign: "middle", margin: 0, isTextBox: true, objectName: `table-row-${i + 1}-reason` });
  }

  s10.addNotes(
    "Quatre choix résument ma philosophie côté backend : garder le contrôle. " +
    "Dapper plutôt qu'Entity Framework Core : j'écris les scripts SQL moi-même, pour de meilleures performances et plus de contrôle. " +
    "C'est un outil intermédiaire entre EF Core et ADO.NET pur. " +
    "Un dispatcher maison plutôt que MediatR : MediatR est passé sous licence commerciale, et l'écrire moi-même m'a permis de comprendre son fonctionnement. " +
    "Des mappers manuels plutôt qu'AutoMapper, lui aussi passé sous licence commerciale : la conversion est explicite, " +
    "et une erreur de mapping se voit dès la compilation. " +
    "FluentValidation plutôt que les DataAnnotations : les règles sont séparées des objets, j'ai plus de contrôle, " +
    "et je peux valider de façon asynchrone, avec un validateur pour les DTO et un autre pour les entités."
  );
  }

  // ---- Slide 11 : sécurité ----------------------------------------------
  {
  const s11 = contentSlide(2, "3 · Stack et architecture");
  s11.addText("Sécurité : plusieurs lignes de défense", { placeholder: "title" });

  // Token flow : Angular <-> API
  const sw = 1.75, sy = 1.5, sh = 2.6, leftX = 0.6, rightX = 4.3;
  const side = async (id, x, Logo, color, name, chips) => {
    s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: sh, rectRadius: RADIUS.lg, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `side-${id}` });
    await panelHeader(s11, x + 0.15, sy + 0.1, sw - 0.25, Logo, color, name, `side-${id}`);
    chips.forEach(([title, sub], k) => {
      const cy = sy + 0.55 + k * 1.0;
      s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: x + 0.1, y: cy, w: sw - 0.2, h: 0.9, rectRadius: RADIUS.md,
        fill: { color: C.accent3 }, line: { type: "none" }, objectName: `side-${id}-chip-${k + 1}` });
      s11.addText(chipText(title, sub), { x: x + 0.1 + CHIP.pad, y: cy + 0.05, w: sw - 0.2 - 2 * CHIP.pad, h: 0.8,
        valign: "middle", margin: 0,
        isTextBox: true, objectName: `side-${id}-chip-${k + 1}-text` });
    });
  };
  await side("angular", leftX, SiAngular, logoColor(BRAND.angular), "Angular", [
    ["Access token", "En mémoire"],
    ["Intercepteur", "Refresh sur 401"],
  ]);
  await side("api", rightX, SiDotnet, logoColor(BRAND.dotnet), "API .NET", [
    ["Refresh token", "Rotation · Révocation"],
    ["Security Stamp", "Révoque un compte"],
  ]);

  // Exchanges, top to bottom
  const ax = leftX + sw + 0.1, aw = rightX - ax - 0.1;
  const exchanges = [
    { label: "Bearer access token", right: true },
    { label: "401 · token expiré", right: false },
    { label: "Refresh via cookie", right: true },
    { label: "Nouveaux tokens", right: false },
  ];
  // Requests in cobalt-700, responses in cobalt-900 (no orange : the 401 is part of the normal flow, not an error)
  exchanges.forEach((ex, i) => {
    const y = 2.2 + i * 0.55;
    s11.addText(ex.label, { x: ax, y: y - 0.25, w: aw, h: 0.22, fontSize: TYPE.xs, bold: true,
      color: ex.right ? C.accent1 : C.text2, align: "center", valign: "bottom", margin: 0, isTextBox: true,
      objectName: `exchange-${i + 1}-label` });
    s11.addShape(pres.shapes.LINE, { x: ax, y, w: aw, h: 0, objectName: `exchange-${i + 1}`,
      line: { color: ex.right ? C.accent1 : C.text2, width: 1.5,
        ...(ex.right ? { endArrowType: "triangle" } : { beginArrowType: "triangle" }) } });
  });

  // Refresh token cookie flags
  const kb = { x: 0.6, y: 4.3, w: rightX + sw - 0.6, h: 0.6 };
  // The content is the flags, on the same line as the label
  const kbText = await darkBand(s11, kb, FaCookieBite, "Cookie", "cookie-band");
  const cookieW = await textWidth("COOKIE", LABEL.fontSize, true) + "COOKIE".length * LABEL.charSpacing / 72;
  s11.addText("COOKIE", { x: kbText.x, y: kb.y, w: cookieW + 0.05, h: kb.h, ...LABEL, color: C.accent3,
    valign: "middle", margin: 0, isTextBox: true, objectName: "cookie-label" });
  let fx = kbText.x + cookieW + BAND.gap;
  for (const flag of ["HttpOnly", "Secure", "SameSite=Strict"]) {
    await pill(s11, flag, { x: fx, y: kb.y + (kb.h - PILL.h) / 2, fill: C.background1, color: C.accent1,
      objectName: `cookie-flag-${flag}` });
    fx += await pillWidth(flag) + 0.1;
  }

  // Other protections
  const others = [
    { icon: FaLock, title: "Argon2id", detail: "Recommandé OWASP" },
    { icon: FaKey, title: "OpenBao", detail: "Secrets hors du code" },
    { icon: FaUserShield, title: "Rôles", detail: "API et Angular" },
  ];
  const oGap = CONTENT.gap, ox = 6.35, ow = 3.05, oh = (CONTENT.bottom - CONTENT.top - 2 * oGap) / 3;
  for (let i = 0; i < others.length; i++) {
    const o = others[i], y = 1.5 + i * (oh + oGap);
    s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: ox, y, w: ow, h: oh, rectRadius: RADIUS.lg, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `protection-${i + 1}` });
    await iconCircle(s11, o.icon, ox + 0.2, y + (oh - CIRCLE.sm) / 2, CIRCLE.sm, o.title, `protection-${i + 1}`);
    s11.addText([
      { text: o.title, options: { fontSize: TYPE.lg, bold: true, color: C.text1, breakLine: true } },
      { text: o.detail, options: { fontSize: TYPE.base, color: C.accent4 } },
    ], { x: ox + 0.2 + CIRCLE.sm + 0.2, y: y + 0.1, w: ow - CIRCLE.sm - 0.55, h: oh - 0.2, valign: "middle", margin: 0,
      isTextBox: true, objectName: `protection-${i + 1}-text` });
  }

  s11.addNotes(
    "L'authentification repose sur des JSON Web Tokens. L'access token reste en mémoire dans un service Angular, jamais dans le localStorage. " +
    "Il est envoyé dans l'en-tête Authorization. Quand il expire, l'API répond 401 : l'intercepteur appelle alors le refresh, puis rejoue la requête. " +
    "Le refresh token voyage dans un cookie HttpOnly, contre le XSS, Secure, SameSite Strict, contre le CSRF, et limité au chemin /api/Auth/. " +
    "Côté API, les refresh tokens sont stockés en base, avec rotation et révocation, et un Security Stamp permet d'invalider tous les tokens d'un compte. " +
    "Les mots de passe sont hachés avec Argon2id, vainqueur de la Password Hashing Competition en 2015 et premier choix de l'OWASP, " +
    "avec la configuration minimale recommandée. " +
    "Les secrets, comme la chaîne de connexion, sont stockés dans OpenBao, le fork open source de HashiCorp Vault, et lus via VaultSharp. " +
    "Enfin, les accès sont filtrés par rôle : avec l'attribut Authorize côté API, et avec des guards côté Angular. " +
    "Une évolution vers des permissions plus granulaires est prévue."
  );
  }

  // ---- Slide 12 : frontend et données -----------------------------------
  {
  const s12 = contentSlide(2, "3 · Stack et architecture");
  s12.addText("Frontend et données", { placeholder: "title" });

  const panel = async (id, x, w, Logo, color, title) => {
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: 1.5, w, h: 3.4, rectRadius: RADIUS.lg, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `panel-${id}` });
    await panelHeader(s12, x + 0.2, 1.6, w - 0.4, Logo, color, title, `panel-${id}`);
  };

  // Left : Angular, 2 x 3 grid of keywords
  const lp = { x: 0.6, w: 4.0 };
  await panel("front", lp.x, lp.w, SiAngular, logoColor(BRAND.angular), "Angular 22");
  const features = [
    ["Signals", "État réactif"], ["Signal Forms", "Validation déclarative"],
    ["Guards", "Auth, login, rôles"], ["Composants", "Champs, recherche, dialogue"],
    ["Lazy loading", "Routes à la demande"], ["SCSS natif", "Mobile first"],
  ];
  const fw = 1.7, fh = 0.8, fGap = 0.12;
  features.forEach(([t, d], i) => {
    const x = lp.x + 0.2 + (i % 2) * (fw + 0.2), y = 2.15 + Math.floor(i / 2) * (fh + fGap);
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: fw, h: fh, rectRadius: RADIUS.md, fill: { color: C.accent3 },
      line: { type: "none" }, objectName: `feature-${i + 1}` });
    s12.addText(chipText(t, d), { x: x + CHIP.pad, y, w: fw - 2 * CHIP.pad, h: fh, valign: "middle", margin: 0, isTextBox: true, objectName: `feature-${i + 1}-text` });
  });

  // Right : simplified database schema (from Database/Diagrams/schema.drawio). The schemas follow their relations :
  // Shop in the middle, as it references the two others. The status of each schema is told orally (already on slide 6).
  const rp = { x: 4.9, w: 4.5 };
  await panel("data", rp.x, rp.w, FaDatabase, logoColor(BRAND.sqlServer), "SQL Server");
  const schemas = [
    { name: "Persons", tables: 6, keys: ["Utilisateurs", "Clients", "Employés"] },
    { name: "Shop", tables: 8, keys: ["Commandes", "Ventes", "Factures"] },
    { name: "Stock", tables: 8, keys: ["Articles", "Vélos"] },
  ];
  const sw = 1.25, sGap = 0.2, sy = 2.05, shH = 0.42, sh = 1.85;
  const schemaX = (i) => rp.x + 0.15 + i * (sw + sGap);
  schemas.forEach((sc, i) => {
    const x = schemaX(i);
    // Detail card, like the employee details of the frontend : gray header, white body
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: sh, rectRadius: RADIUS.md, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `schema-${sc.name}` });
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: shH, rectRadius: RADIUS.md, fill: { color: C.accent5 },
      line: { type: "none" }, objectName: `schema-${sc.name}-header` });
    s12.addShape(pres.shapes.RECTANGLE, { x, y: sy + shH / 2, w: sw, h: shH / 2, fill: { color: C.accent5 },
      line: { type: "none" }, objectName: `schema-${sc.name}-header-bottom` });
    s12.addText(sc.name, { x: x + 0.12, y: sy, w: sw - 0.2, h: shH, fontSize: TYPE.sm, bold: true, color: C.accent4,
      valign: "middle", margin: 0, isTextBox: true,
      objectName: `schema-${sc.name}-header-text` });
    // Summary instead of the full table list (the complete schema is in the repository)
    s12.addText([
      { text: String(sc.tables), options: { fontSize: TYPE.xxl, bold: true, color: C.text1, breakLine: true } },
      { text: "tables", options: { fontSize: TYPE.xs, color: C.accent4, breakLine: true, paraSpaceAfter: 6 } },
      ...sc.keys.map((k, n) => ({ text: k, options: { fontSize: TYPE.sm, color: C.text1, breakLine: n < sc.keys.length - 1 } })),
    ], { x: x + 0.12, y: sy + shH + 0.08, w: sw - 0.2, h: sh - shH - 0.14, valign: "top",
      margin: 0, isTextBox: true, objectName: `schema-${sc.name}-summary` });
  });
  // Shop references Persons and Stock (customers, employees, articles, bikes) : one arrow in each gap, towards the referenced schema
  const linkY = sy + sh / 2, linkStyle = { color: C.accent4, width: 1.5 };
  s12.addShape(pres.shapes.LINE, { x: schemaX(0) + sw + 0.02, y: linkY, w: sGap - 0.04, h: 0,
    objectName: "link-shop-persons", line: { ...linkStyle, beginArrowType: "triangle" } });
  s12.addShape(pres.shapes.LINE, { x: schemaX(1) + sw + 0.02, y: linkY, w: sGap - 0.04, h: 0,
    objectName: "link-shop-stock", line: { ...linkStyle, endArrowType: "triangle" } });

  // How the database is organized (SQL Server is required by the instructions, so no comparison with NoSQL)
  const wq = { x: rp.x + 0.15, y: 4.05, w: rp.w - 0.3, h: 0.7 };
  const wqText = await darkBand(s12, wq, FaSitemap, "Schémas", "db-organization", RADIUS.md);
  bandText(s12, wqText, "3 SCHÉMAS MÉTIER", "22 tables · 32 clés étrangères", "db-organization-text");

  s12.addNotes(
    "Côté frontend, j'ai choisi Angular 22 : il est plus structuré que d'autres stacks comme React, " +
    "et plus proche de .NET, avec son côté orienté objet et l'injection de dépendances. " +
    "Il intègre aussi des outils comme les guards, les intercepteurs et le routing. " +
    "L'état est géré avec les signals, et les formulaires avec les Signal Forms, une API plus récente que les Reactive Forms, " +
    "avec une validation déclarative par schémas, qui garantit des données correctes avant l'envoi à l'API. " +
    "Les guards filtrent l'accès : connexion, page de login, rôles. " +
    "J'ai écrit des composants partagés et réutilisables : les champs de formulaire (texte, nombre, date, liste, case à cocher), " +
    "la recherche et la boîte de confirmation, qui communiquent avec les pages par input et output. " +
    "Les routes sont chargées à la demande, et le design est en SCSS natif, mobile first, avec media queries, mixins et variables. " +
    "Côté données, la base SQL Server est découpée en trois schémas : Persons, déjà réalisé, Stock, en cours, et Shop, prévu. " +
    "Shop fait référence aux deux autres : une commande pointe vers un client, un employé et des articles. " +
    "SQL Server était imposé ; j'ai découpé la base en trois schémas pour séparer les domaines métier. " +
    "Elle compte 22 tables et 32 clés étrangères, bien au-delà des 5 tables minimum demandées. " +
    "Le schéma complet est disponible au format draw.io dans le dépôt."
  );
  }

  // ---- Slides 13 to 17 : démo et code ----------------------------------------
  pres.addSection({ title: "4 · Démo et code" });

  // Step card of slides 13 to 15 (4 in a row, too narrow for the icon on the left of the title as on slide 4) :
  // the icon on top, then the title and the detail with the styles of slide 4, at the card size (16 / 12)
  const STEP = { w: (8.8 - 3 * CONTENT.gap) / 4, pad: 0.25 };
  const stepCard = async (sl, x, y, h, Icon, title, detail, name) => {
    sl.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: STEP.w, h, rectRadius: RADIUS.lg, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: name });
    await iconCircle(sl, Icon, x + STEP.pad, y + 0.35, CIRCLE.sm, title, name);
    sl.addText(title, { x: x + STEP.pad, y: y + 1.1, w: STEP.w - 2 * STEP.pad, h: 0.35, fontSize: TYPE.lg, bold: true,
      color: C.text1, valign: "top", margin: 0, isTextBox: true, objectName: `${name}-title` });
    sl.addText(detail, { x: x + STEP.pad, y: y + 1.5, w: STEP.w - 2 * STEP.pad, h: 0.6, fontSize: TYPE.base,
      color: C.accent4, valign: "top", margin: 0, isTextBox: true, objectName: `${name}-detail` });
  };

  // ---- Slide 13 : mise en place -------------------------------------------
  {
  const s13 = contentSlide(3, "4 · Démo et code"); // no slide name in the kicker : the title already says it
  s13.addText("Mise en place", { placeholder: "title" });
  const steps = [
    { icon: SiDocker, title: "Projets", detail: "VS Code + Docker" },
    { icon: FaKey, title: "Vault", detail: "Unseal" },
    { icon: FaPlay, title: "Serveurs", detail: "Mode dev" },
    { icon: FaDesktop, title: "Navigateur", detail: "localhost:8080" },
  ];
  // No band : the cards are centered vertically in the content area
  const sw = STEP.w, sGap = CONTENT.gap, sh = 2.5, sy = CONTENT.top + (CONTENT.bottom - CONTENT.top - sh) / 2;
  for (let i = 0; i < steps.length; i++) {
    const st = steps[i], x = 0.6 + i * (sw + sGap), name = `setup-${i + 1}`;
    await stepCard(s13, x, sy, sh, st.icon, st.title, st.detail, name);
    // Arrow to the next step, in the gap between the cards (cobalt line, as on slides 4 and 9)
    if (i < steps.length - 1) {
      s13.addShape(pres.shapes.LINE, { x: x + sw + 0.06, y: sy + sh / 2, w: sGap - 0.12, h: 0, objectName: `${name}-arrow`,
        line: { color: C.accent1, width: 1.5, endArrowType: "triangle" } });
    }
  }
  s13.addNotes("Mise en place. 1. Les projets Backend et Frontend sont ouverts dans VS Code (Reopen in Container) : " +
    "les conteneurs démarrent (API, base de données, DB Init et Vault, puis le client), chaque DevContainer surchargeant " +
    "le compose principal avec son compose.devcontainer.yml. 2. L'unseal du Vault par le script unseal_vault.sh, " +
    "depuis la machine hôte. 3. Le lancement des serveurs de dev dans les conteneurs : dotnet watch pour l'API, " +
    "npm start pour Angular. 4. Le client s'ouvre dans le navigateur sur localhost:8080, les appels /api étant redirigés vers l'API.");
  }

  // Demo slide : the 4 points of the guide (display, action, result, error), then the app
  const demoSlide = async (slideName, title, steps, notes, band = "Passage à l'application") => {
    const sl = contentSlide(3, "4 · Démo et code", slideName);
    sl.addText(title, { placeholder: "title" });
    const icons = [FaEye, FaMousePointer, FaCheckCircle, FaExclamationTriangle];
    const titles = ["Affichage", "Action", "Résultat", "Erreur"];
    const bb = { x: 0.6, y: 4.3, w: 8.8, h: 0.6 }; // as the bands of slides 3 and 11
    const dy = CONTENT.top, dh = bb.y - CONTENT.gap - dy;
    for (let i = 0; i < 4; i++) {
      await stepCard(sl, 0.6 + i * (STEP.w + CONTENT.gap), dy, dh, icons[i], titles[i], steps[i], `step-${i + 1}`);
    }
    // Then, switch to the application
    const bbText = await darkBand(sl, bb, FaPlay, "Lecture", "to-app-band");
    bandText(sl, bbText, "DÉMO", band, "to-app-text");
    sl.addNotes(notes);
  };

  // Code tour slide : no code extract (the code is shown in the IDE), the files to open in order, on 2 columns of 4 rows.
  // The 8th cell is a light banner that points back to the slides of part 3.
  const codeTourSlide = async (slideName, title, items, reminder, notes) => {
    const sl = contentSlide(3, "4 · Démo et code", slideName);
    sl.addText(title, { placeholder: "title" });
    const rGap = CONTENT.gap, cGap = CONTENT.gap, rows = 4;
    const cw = (8.8 - cGap) / 2, rh = (CONTENT.bottom - CONTENT.top - (rows - 1) * rGap) / rows;
    const cell = (k) => ({ x: 0.6 + Math.floor(k / rows) * (cw + cGap), y: CONTENT.top + (k % rows) * (rh + rGap), w: cw, h: rh });
    for (let k = 0; k < items.length; k++) {
      const [t, file] = items[k], b = cell(k), name = `tour-${k + 1}`;
      sl.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...b, rectRadius: RADIUS.lg, fill: { color: C.background1 },
        line: { color: C.accent5, width: 1 }, objectName: name });
      const n = 0.4;
      sl.addText(String(k + 1), { shape: pres.shapes.OVAL, x: b.x + 0.2, y: b.y + (b.h - n) / 2, w: n, h: n,
        fill: { color: C.accent3 }, color: C.accent1, fontSize: TYPE.base, bold: true, align: "center", valign: "middle",
        margin: 0, isTextBox: true, objectName: `${name}-number` }); // light cobalt : orange is for icons only
      const tx = b.x + 0.2 + n + 0.2;
      sl.addText([
        { text: t, options: { fontSize: TYPE.md, bold: true, color: C.text1, breakLine: true } },
        { text: file, options: { fontSize: TYPE.xs, fontFace: "Consolas", color: C.accent4 } },
      ], { x: tx, y: b.y + 0.05, w: b.x + b.w - 0.2 - tx, h: b.h - 0.1, valign: "middle", margin: 0,
        isTextBox: true, objectName: `${name}-text` });
    }
    const rb = cell(items.length);
    const rbText = await tintBand(sl, rb, FaSitemap, "Rappel", "reminder-band");
    sl.addText(reminder, { ...rbText, ...TINT_TEXT, bold: true, valign: "middle", margin: 0, isTextBox: true,
      objectName: "reminder-text" });
    sl.addNotes(notes);
  };

  // ---- Slide 14 : démo 1, les employés et les clients ----------------------
  // One slide for both : the employees are shown in full (same logic as the customers, with more), the customers briefly
  await demoSlide(null, "Démo 1 : Employés et clients", // no slide name in the kicker : the title already says it
    ["Fiche employé", "Nouveau mot de passe", "Connexion d'un mécanicien", "Données déjà utilisées"],
    "Démo 1 : connexion en tant qu'administrateur, puis la gestion des employés, plus complète que celle des clients qui suit " +
    "la même logique. Le panneau avec les données de profil, la création et la modification d'un employé, puis le remplacement " +
    "du mot de passe. Ensuite, la création ou la modification avec des données déjà utilisées par un autre employé : l'API " +
    "renvoie une erreur attendue, affichée au bon endroit du formulaire. Un passage rapide sur les clients : mêmes écrans, " +
    "mêmes contrôles. Enfin, je me connecte avec un employé qui a un autre rôle : un mécanicien, qui sert aussi pour la démo du stock.",
    "Connexion à l'application en tant qu'administrateur et mécanicien");

  // ---- Slide 15 : démo 2, le stock -----------------------------------------
  // Display only (roles and forms work as in demo 1) : the links between the stock elements, in the style of slide 7.
  // Each arrow goes from an element to the one it references (as on slide 12).
  {
  const s15 = contentSlide(3, "4 · Démo et code"); // no slide name in the kicker : the title already says it
  s15.addText("Démo 2 : Stock", { placeholder: "title" });
  // Box of the map : a cobalt icon on the left (as the logos of slide 7), the name and a detail
  const mapBox = async (b, x, y, w, h, radius) => {
    s15.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w, h, rectRadius: radius, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `box-${b.id}` });
    const is = 0.3;
    s15.addImage({ data: await icon(b.icon, hex(PALETTE.cobalt700)), x: x + 0.15, y: y + (h - is) / 2, w: is, h: is,
      altText: b.name, objectName: `box-${b.id}-icon` });
    s15.addText([
      { text: b.name, options: { fontSize: TYPE.base, bold: true, color: C.text1, breakLine: true } },
      { text: b.sub, options: { fontSize: TYPE.sm, color: C.accent4 } },
    ], { x: x + 0.15 + is + 0.12, y, w: w - is - 0.37, h, valign: "middle", margin: 0, isTextBox: true,
      objectName: `box-${b.id}-text` });
  };
  const arrow = (x, y, w, h, name, opts) => s15.addShape(pres.shapes.LINE, { x, y, w, h, objectName: name,
    line: { color: C.accent1, width: 1.5, ...opts } });

  // Frame of the shared elements (as the Compose frame of slide 7)
  const sf = { x: 0.6, y: CONTENT.top, w: 8.8, h: 1.1 };
  s15.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...sf, rectRadius: RADIUS.lg, fill: { color: C.accent3, transparency: 50 },
    line: { color: C.accent1, width: 1.25, dashType: "dash" }, objectName: "shared-frame" });
  s15.addImage({ data: await icon(FaLayerGroup, hex(PALETTE.cobalt700)), x: sf.x + 0.25, y: sf.y + 0.1, w: 0.24, h: 0.24,
    altText: "Éléments partagés", objectName: "shared-frame-icon" });
  s15.addText("PARTAGÉS PAR LES ARTICLES ET LES MODÈLES", { x: sf.x + 0.6, y: sf.y + 0.06, w: 5, h: 0.32, ...LABEL,
    color: C.accent1, valign: "middle", margin: 0, isTextBox: true, objectName: "shared-frame-label" });
  const shared = [
    { id: "brand", icon: FaTag, name: "Marque", sub: "Fabricant" },
    { id: "category", icon: FaSitemap, name: "Catégorie", sub: "Hiérarchique" },
    { id: "vat", icon: FaPercent, name: "Taux de TVA", sub: "Prix TVAC" },
  ];
  const fPad = 0.25, fGap = 0.3, fw = (sf.w - 2 * fPad - 2 * fGap) / 3, fy = sf.y + 0.42, fh = sf.h - 0.42 - 0.12;
  for (let i = 0; i < shared.length; i++) await mapBox(shared[i], sf.x + fPad + i * (fw + fGap), fy, fw, fh, RADIUS.md);

  // The elements of the stock, on the slide background
  const items = [
    { id: "article", icon: FaBox, name: "Article", sub: "Suivi en quantité" },
    { id: "bike-model", icon: FaBicycle, name: "Modèle de vélo", sub: "Le catalogue" },
    { id: "bike-unit", icon: FaBarcode, name: "Unité de vélo", sub: "N° de série, statut" },
    { id: "location", icon: FaWarehouse, name: "Emplacement", sub: "Lieu de stockage" },
  ];
  const iy = sf.y + sf.h + 0.5, ih = 4.3 - CONTENT.gap - iy; // up to the band, 0.3 above it
  const ix = (i) => 0.6 + i * (STEP.w + CONTENT.gap);
  for (let i = 0; i < items.length; i++) await mapBox(items[i], ix(i), iy, STEP.w, ih, RADIUS.lg);
  // Article and bike model reference the shared elements
  for (const i of [0, 1]) arrow(ix(i) + STEP.w / 2, sf.y + sf.h + 0.06, 0, iy - sf.y - sf.h - 0.12, `arrow-${items[i].id}-shared`,
    { beginArrowType: "triangle" });
  // A bike unit references its model (n units for 1 model) and its location
  arrow(ix(1) + STEP.w + 0.06, iy + ih / 2, CONTENT.gap - 0.12, 0, "arrow-unit-model", { beginArrowType: "triangle" });
  arrow(ix(2) + STEP.w + 0.06, iy + ih / 2, CONTENT.gap - 0.12, 0, "arrow-unit-location", { endArrowType: "triangle" });

  const sb = { x: 0.6, y: 4.3, w: 8.8, h: 0.6 }; // as the bands of the demo slides
  const sbText = await darkBand(s15, sb, FaPlay, "Lecture", "to-app-band");
  bandText(s15, sbText, "DÉMO", "Connexion à l'application en tant qu'administrateur", "to-app-text");
  s15.addNotes("Démo 2 : le stock, en affichage seulement : les rôles et les formulaires fonctionnent comme dans la démo 1. " +
    "Je montre plutôt les liens entre les éléments. Les articles (accessoires, pièces) sont suivis en quantité, avec un minimum " +
    "et un maximum. Les vélos sont décrits par un modèle (le catalogue), et chaque vélo physique est une unité, avec son numéro " +
    "de série, son statut et son emplacement. Les articles et les modèles partagent les marques, les catégories (hiérarchiques, " +
    "avec une catégorie parente) et les taux de TVA ; ils peuvent aussi avoir des images. Je repasse en administrateur, " +
    "car le mécanicien ne voit pas les onglets Brands, Categories, Locations et VAT rates.");
  }

  // ---- Slide 16 : code, Docker et backend ----------------------------------
  await codeTourSlide(null, "Code : Backend", [ // no slide name in the kicker : the title already says it
    ["Docker", "compose · devcontainer · Dockerfile"],
    ["Clean Architecture", "Domain → AppCore → Infra → WebApi"],
    ["Démarrage et services", "Program.cs"],
    ["Cycle d'une requête", "StockArticleController → … → Repository"],
    ["Stock générique", "StockControllerBase · StockRepositoryBase"],
    ["Vault et IOptions<T>", "VaultConfigurationProvider"],
    ["Seed de l'admin", "AdminSeederHostedService"],
  ], "Voir slides 7, 8 et 9",
    "Parcours du code backend, dans l'IDE. D'abord l'architecture Docker : le compose principal, sa surcharge compose.devcontainer.yml " +
    "et le Dockerfile. Ensuite la hiérarchie des projets (Clean Architecture : Domain, AppCore, Infrastructure, WebApi), " +
    "Program.cs et l'enregistrement des services, puis le cycle d'une requête du contrôleur du stock jusqu'au repository " +
    "(appui sur la slide 9). La différence entre les commandes et queries des clients et des employés, écrites par entité, " +
    "et le stock, générique des contrôleurs aux repositories. L'intégration du Vault par IOptions<T>, le VaultConfigurationProvider " +
    "et ConnectionExtensions. Enfin, le seed de l'utilisateur admin par un HostedService.");

  // ---- Slide 17 : code, frontend --------------------------------------------
  await codeTourSlide(null, "Code : Frontend", [ // no slide name in the kicker : the title already says it
    ["Clean Architecture", "domain → appCore → infra → presentation"],
    ["Guards sur les routes", "AuthGuard · LoginGuard · RoleGuards"],
    ["Interceptors", "auth-interceptor.ts"],
    ["Services", "*-service · *-permissions-service"],
    ["Formulaires et validateurs", "forms/models · forms/validations"],
    ["Pages et composants", "presentation/pages · components"],
    ["Style SCSS", "styles/tokens · mobile first"],
  ], "Voir slides 8 et 12",
    "Parcours du code frontend. La hiérarchie des dossiers, avec la même logique que le backend (Domain, AppCore, Infrastructure, " +
    "Presentation). Les guards posés sur les routes, l'intercepteur d'authentification (injection du token, rafraîchissement et " +
    "rejeu sur 401), les services : les repositories qui parlent à l'API et les services de permissions. Puis les formulaires, " +
    "leurs modèles et leurs schémas de validation, les pages et les composants partagés, et le style SCSS (tokens, mobile first).");

  // ---- Slide 18 : bilan et suite ------------------------------------------
  pres.addSection({ title: "Conclusion" });
  {
  const s17 = contentSlide(4, "Conclusion"); // no slide name in the kicker : the title already says it
  s17.addText("Bilan et suite", { placeholder: "title" });
  const columns = [
    { id: "difficulties", icon: FaMountain, title: "Difficultés/Challenges", items: ["JWT, au-delà du cours", "DevContainers avec Compose", "OpenBao et IOptions<T>", "Fonctionnalités avancées d'Angular"] },
    { id: "next", icon: FaRoute, title: "Et ensuite", items: ["Tests unitaires", "Permissions granulaires", "Procédures stockées",
      "Tests d'architecture", "Sécuriser la DB", "Kubernetes", "…"] },
  ];
  const cw17 = 4.25, cGap = 0.3;
  for (let i = 0; i < columns.length; i++) {
    const col = columns[i], x = 0.6 + i * (cw17 + cGap);
    s17.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: 1.5, w: cw17, h: 3.4, rectRadius: RADIUS.lg, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `panel-${col.id}` });
    await iconCircle(s17, col.icon, x + 0.25, 1.75, CIRCLE.sm, col.title, `panel-${col.id}`);
    s17.addText(col.title, { x: x + 0.95, y: 1.75, w: cw17 - 1.2, h: 0.5, fontSize: TYPE.lg, bold: true, color: C.text1,
      valign: "middle", margin: 0, isTextBox: true, objectName: `panel-${col.id}-title` });
    s17.addText(col.items.map((t, k) => ({ text: t, options: { bullet: true, breakLine: k < col.items.length - 1 } })),
      { x: x + 0.3, y: 2.5, w: cw17 - 0.6, h: 2.3, fontSize: TYPE.md, color: C.text1, paraSpaceAfter: 6, // 7 lines on the right
        valign: "top", margin: 0, isTextBox: true, objectName: `panel-${col.id}-items` });
  }
  s17.addNotes("Bilan. Quatre difficultés. D'abord le JWT : j'ai dû me documenter pour mieux comprendre ce que nous avions vu " +
    "au cours (access token en mémoire, refresh token en cookie, rotation, Security Stamp). Ensuite la mise en place des conteneurs " +
    "et des DevContainers : j'avais déjà utilisé des DevContainers, mais jamais avec un fichier Compose, qu'il faut surcharger " +
    "pour chaque projet. Enfin l'intégration d'OpenBao : comprendre comment le faire fonctionner (init, unseal, AppRole), " +
    "puis ajouter une couche d'abstraction pour que les services accèdent aux secrets par des IOptions<T>, grâce au " +
    "VaultConfigurationProvider, sans savoir qu'ils viennent du Vault. Et Angular : je ne connaissais que très peu ce framework " +
    "avant la formation. Venant de React, il a fallu apprendre sa structure, puis ses fonctionnalités avancées " +
    "(signaux, Signal Forms, guards, interceptors avec le rejeu sur 401, lazy loading), et je dois avouer que je le préfère maintenant à React. Ensuite, en priorité : réécrire moi-même les tests unitaires depuis le début (une partie a été rédigée avec Claude Code " +
    "pour valider ce que j'avais écrit, et je veux comprendre comment chaque test fonctionne), puis des permissions plus " +
    "granulaires que les rôles, et simplifier les repositories en déplaçant les requêtes SQL dans des procédures stockées " +
    "côté base de données. Ensuite des tests d'architecture, et sécuriser la base de données : aujourd'hui l'API s'y connecte " +
    "avec le compte sa, l'administrateur de SQL Server. Je veux lui donner un compte dédié, avec seulement les droits dont elle a besoin " +
    "(avec les procédures stockées, uniquement le droit de les exécuter), et valider le certificat du serveur plutôt que de lui faire " +
    "confiance d'office. Puis passer de Docker Compose à Kubernetes pour orchestrer les conteneurs. Et la liste n'est pas finie. Si on me pose la question : canMatch sur les routes, " +
    "pour ne pas charger le code d'une page que le rôle ne peut pas ouvrir.");
  }

  // ---- Slide 19 : merci -------------------------------------------------
  {
  const s18 = pres.addSlide({ masterName: "TITLE_DARK_LEFT", sectionTitle: "Conclusion" });
  // Same composition as the title slide, to close the talk
  s18.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.9, y: 1.6, w: 1.0, h: 1.0, rectRadius: RADIUS.lg,
    fill: { color: C.accent2 }, line: { type: "none" }, objectName: "brand-square" });
  s18.addImage({ data: await icon(FaBicycle), x: 1.1, y: 1.8, w: 0.6, h: 0.6,
    altText: "Icône de vélo", objectName: "brand-icon" });
  s18.addText("Merci !", { placeholder: "title" });
  s18.addText("Des questions ?", { placeholder: "body" });
  s18.addShape(pres.shapes.LINE, { x: 0.9, y: 2.95, w: 1.0, h: 0, line: { color: C.accent1, width: 1.25 },
    objectName: "separator" });
  s18.addText([
    { text: "Jonathan Lefebvre", options: { fontSize: TYPE.md, bold: true } },
    { text: "  -  www.jonathanlefebvre.dev", options: { fontSize: TYPE.md, color: C.accent3 } },
  ], { placeholder: "author" });
  githubLine(s18);
  await pill(s18, "Technofutur TIC  ·  .NET Cloud Computing", { x: 0.9, y: 3.88 + TITLE_PILL_SHIFT - PILL.h / 2,
    fill: C.accent3, color: C.accent1, objectName: "training-pill" });
  await pill(s18, "Juillet à décembre 2026", { x: 0.9, y: 3.88 + TITLE_PILL_SHIFT + PILL.h / 2 + 0.1,
    fill: C.accent3, color: C.accent1, objectName: "training-dates-pill" });
  // QR code of the website, top right : on a white card (its quiet zone on the dark background), right edge on the author line (9.1)
  const qr = { x: 7.8, y: 0.4, s: 1.3, pad: 0.06 };
  s18.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: qr.x, y: qr.y, w: qr.s, h: qr.s, rectRadius: RADIUS.lg,
    fill: { color: C.background1 }, line: { type: "none" }, objectName: "qr-card" });
  s18.addImage({ path: path.join(__dirname, "assets", "qr-code-dev-cropped.png"), x: qr.x + qr.pad, y: qr.y + qr.pad,
    w: qr.s - 2 * qr.pad, h: qr.s - 2 * qr.pad, altText: "QR code vers www.jonathanlefebvre.dev", objectName: "qr-code" });
  s18.addNotes("Merci pour votre attention. Je suis disponible pour vos questions.");
  }


  require("fs").mkdirSync(path.dirname(OUT), { recursive: true });
  await pres.writeFile({ fileName: OUT });
  await applyTheme(OUT, THEME);
  console.log("Written", path.resolve(OUT));
})().catch((e) => { console.error(e); process.exit(1); });
