// Generates the presentation deck using the frontend "Cobalt" palette (Frontend/src/app/presentation/styles/tokens).
//
// Usage (from the Slides/ folder) :
//   npm install          (once)
//   npm run build        -> BikeShopManager-test-mise-en-page-v2.pptx
//   node build-slides.js other-name.pptx
const path = require("path");
const pptxgen = require("pptxgenjs");
const React = require("react");
const ReactDOMServer = require("react-dom/server");
const sharp = require("sharp");
const { FaBicycle, FaVrCardboard, FaReact, FaGraduationCap, FaCashRegister, FaGlobeEurope, FaEuroSign, FaWrench,
  FaStore, FaCheckCircle, FaArrowRight, FaTools, FaMapMarkerAlt, FaPuzzlePiece, FaBullseye,
  FaDesktop, FaScroll, FaExchangeAlt, FaVial, FaClone,
  FaDatabase, FaLock, FaKey, FaUserShield, FaCookieBite } = require("react-icons/fa");
// Writes the palette into the deck's theme (pptxgenjs only writes Office's default colors).
const { SiAngular, SiDotnet, SiOpenbao, SiDocker } = require("react-icons/si");
const { applyTheme } = require("./scripts/apply_theme.js");

const OUT = path.resolve(__dirname, process.argv[2] || "BikeShopManager-test-mise-en-page-v2.pptx");

// Palette "Cobalt" (tokens/_colors.scss)
const THEME = {
  name: "BikeShopManager Cobalt",
  headFontFace: "Sora",
  bodyFontFace: "Sora",
  colors: {
    dk1: "1C1917", // neutral-900 : text
    lt1: "FFFFFF", // surface
    dk2: "1E3A8A", // cobalt-900 : nav bar
    lt2: "FAFAF9", // neutral-50 : page background
    accent1: "1D4ED8", // cobalt-700 : primary
    accent2: "C2410C", // orange-700 : accent / icons
    accent3: "DBEAFE", // cobalt-100 : primary tint
    accent4: "57534E", // neutral-600 : muted text
    accent5: "E7E5E4", // neutral-200 : borders
    accent6: "15803D", // green-700 : success
    hlink: "1D4ED8",
    folHlink: "1E40AF",
  },
};

// Technology logos (slides 7, 11, 12) : true = each brand's own color, false = Cobalt palette (cobalt-700)
const BRAND_LOGOS = false;
const logoColor = (brand) => (BRAND_LOGOS ? brand : "#1D4ED8");

async function icon(Comp, color = "#FFFFFF", size = 512) {
  const svg = ReactDOMServer.renderToStaticMarkup(React.createElement(Comp, { color, size }));
  const buf = await sharp(Buffer.from(svg)).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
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
          fontSize: 40, bold: true, color: C.background1, align: "left", valign: "middle", margin: 0 }, text: "Titre" } },
      { placeholder: { options: { name: "body", type: "body", x: 2.15, y: 2.25, w: 7.0, h: 0.45,
          fontSize: 18, color: C.accent3, align: "left", valign: "top", margin: 0 }, text: "Sous-titre" } },
      { placeholder: { options: { name: "author", type: "body", x: 0.9, y: 3.25, w: 8.2, h: 0.35,
          fontSize: 12, color: C.background1, align: "left", valign: "top", margin: 0 }, text: "Auteur" } },
    ],
  });

  pres.defineSlideMaster({
    title: "CONTENT_LIGHT",
    background: { color: C.background2 },
    margin: [0.5, 0.6, 0.5, 0.6],
    objects: [
      { placeholder: { options: { name: "kicker", type: "body", x: 0.6, y: 0.35, w: 8.8, h: 0.24,
          fontSize: 10, bold: true, color: C.accent4, charSpacing: 2, margin: 0 }, text: "Partie" } },
      { placeholder: { options: { name: "title", type: "title", x: 0.6, y: 0.72, w: 8.8, h: 0.65,
          fontSize: 30, bold: true, color: C.text1, valign: "top", margin: 0 }, text: "Titre" } },
      { text: { text: "Bike Shop Manager", options: { x: 0.6, y: 5.17, w: 6, h: 0.3,
          fontSize: 10, color: C.accent4, valign: "top", margin: 0 } } },
    ],
    slideNumber: { x: 8.9, y: 5.17, w: 0.5, h: 0.3, fontSize: 10, color: C.accent4, align: "right", margin: 0 },
  });
  // Parts of the talk : the kicker of each content slide
  const PARTS = ["1 · QUI SUIS-JE", "2 · LE SUJET", "3 · STACK ET ARCHITECTURE", "4 · DÉMO ET CODE", "CONCLUSION"];
  // The kicker reads "part · slide name" (the slide name is left out on the single slide of part 1)
  const contentSlide = (partIndex, sectionTitle, slideName) => {
    const sl = pres.addSlide({ masterName: "CONTENT_LIGHT", sectionTitle });
    // Grays of the frontend : the part in neutral-600 (muted text), the slide name in neutral-500 (lighter)
    sl.addText(slideName
      ? [{ text: `${PARTS[partIndex]} · ` }, { text: slideName.toUpperCase(), options: { color: "78716C" } }]
      : PARTS[partIndex], { placeholder: "kicker" });
    return sl;
  };

  // ---- Slide 1 : title -------------------------------------------------
  pres.addSection({ title: "Introduction" });
  const s1 = pres.addSlide({ masterName: "TITLE_DARK_LEFT", sectionTitle: "Introduction" });
  // Touches of the secondary colors : the orange of the active menu entry behind the icon,
  // and the training in a light cobalt pill (like the role badge of the profile page)
  s1.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.9, y: 1.6, w: 1.0, h: 1.0, rectRadius: 0.15,
    fill: { color: C.accent2 }, line: { type: "none" }, objectName: "brand-square" });
  s1.addImage({ data: await icon(FaBicycle), x: 1.1, y: 1.8, w: 0.6, h: 0.6,
    altText: "Icône de vélo", objectName: "brand-icon" });
  s1.addText("Bike Shop Manager", { placeholder: "title" });
  s1.addText("Gestion commerciale pour magasins de vélos", { placeholder: "body" });
  // Subtle short separator, centered between the logo and subtitle (bottom ~2.6in) and the top of the name (~3.3in)
  s1.addShape(pres.shapes.LINE, { x: 0.9, y: 2.95, w: 1.0, h: 0, line: { color: C.accent1, width: 1.25 },
    objectName: "separator" });
  s1.addText([
    { text: "Jonathan Lefebvre", options: { fontSize: 14, bold: true } },
    { text: "  -  Projet de fin de formation", options: { fontSize: 14, color: C.accent3 } },
  ], { placeholder: "author" });
  s1.addText(".NET Cloud Computing  ·  Technofutur TIC", { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5,
    x: 0.9, y: 3.7, w: 3.75, h: 0.36, fill: { color: C.accent3 }, color: C.accent1, fontSize: 11, bold: true,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "training-pill" });
  s1.addNotes("Bonjour, je m'appelle Jonathan Lefebvre et je vais vous présenter Bike Shop Manager, un logiciel de gestion commerciale pensé pour les magasins de vélos.");

  // ---- Slide 2 : parcours ---------------------------------------------
  pres.addSection({ title: "1 · Qui suis-je" });
  const s2 = contentSlide(0, "1 · Qui suis-je");
  s2.addText("Histoire d'un aller et retour", { placeholder: "title" });

  // Profile card (same look as the employee profile summary of the app)
  const card = { x: 0.6, y: 1.5, w: 2.55, h: 3.4 };
  s2.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...card, rectRadius: 0.15, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "profile-card" });
  const ph = 1.2;
  s2.addImage({ data: await roundPhoto(path.join(__dirname, "assets", "photo-profil.jpg")),
    x: card.x + (card.w - ph) / 2, y: card.y + 0.25, w: ph, h: ph,
    altText: "Photo de Jonathan Lefebvre", objectName: "photo" });
  const cardText = (text, dy, h, opts, name) => s2.addText(text, { x: card.x + 0.15, y: card.y + dy, w: card.w - 0.3, h,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: name, ...opts });
  cardText("Jonathan Lefebvre", 1.58, 0.35, { fontSize: 16, bold: true, color: C.text1 }, "name");
  cardText("Développeur full-stack", 1.93, 0.27, { fontSize: 12, color: C.text1 }, "role");
  cardText("39 ans  ·  Belgique", 2.2, 0.27, { fontSize: 11, color: C.accent4 }, "age");
  s2.addText(".NET · Angular", { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5,
    x: card.x + 0.3, y: card.y + 2.6, w: card.w - 0.6, h: 0.34, fill: { color: C.accent3 }, color: C.accent1,
    fontSize: 12, bold: true, align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "role-badge" });
  cardText("www.jonathanlefebvre.dev", 3.03, 0.25, { fontSize: 10, color: C.accent1, underline: { style: "sng" },
    hyperlink: { url: "https://www.jonathanlefebvre.dev" } }, "website");

  // Timeline : dots on a vertical line, the current step highlighted in the primary color
  const steps = [
    { icon: FaVrCardboard, label: "2015 – 2022", title: "Développeur XR et jeux vidéo",
      detail: "Unity (C#) · Unreal (C++) · VR, AR, mobile" },
    { icon: FaBicycle, label: "2022 – 2026", title: "Mécanicien et vendeur cycle",
      detail: "Formation IFAPME · Decathlon · Graines de Vélo" },
    { icon: FaReact, label: "2024 – 2026", title: "Retour au code par le web",
      detail: "Fiches vélo en PDF · suspensions · portfolios · CV en ligne" },
    { icon: FaGraduationCap, label: "2026  ·  AUJOURD'HUI", title: "Formation .NET Cloud Computing",
      detail: "Technofutur TIC · projet Bike Shop Manager", current: true },
  ];
  const lx = 3.55, rowH = 0.85, dot = 0.5;
  const rowY = (i) => card.y + i * rowH;
  const last = steps.length - 1;
  s2.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: lx - 0.15, y: rowY(last) + 0.03, w: 9.4 - (lx - 0.15), h: rowH - 0.06,
    rectRadius: 0.1, fill: { color: C.accent3 }, line: { type: "none" }, objectName: "step-current-bg" });
  s2.addShape(pres.shapes.LINE, { x: lx + dot / 2, y: rowY(0) + rowH / 2, w: 0, h: last * rowH,
    line: { color: C.accent5, width: 2 }, objectName: "timeline-line" });
  for (let i = 0; i < steps.length; i++) {
    const st = steps[i];
    const ry = rowY(i);
    s2.addShape(pres.shapes.OVAL, { x: lx, y: ry + (rowH - dot) / 2, w: dot, h: dot,
      fill: { color: st.current ? C.accent1 : C.accent2 }, line: { type: "none" },
      objectName: `step-${i + 1}-circle` });
    s2.addImage({ data: await icon(st.icon), x: lx + 0.12, y: ry + (rowH - 0.26) / 2, w: 0.26, h: 0.26,
      altText: st.title, objectName: `step-${i + 1}-icon` });
    s2.addText([
      { text: st.label, options: { fontSize: 10, bold: true, color: st.current ? C.accent1 : C.accent2, charSpacing: 1, breakLine: true } },
      { text: st.title, options: { fontSize: 15, bold: true, color: C.text1, breakLine: true } },
      { text: st.detail, options: { fontSize: 12, color: C.accent4 } },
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
    "SuspTune, une application de gestion des réglages de suspensions ; mon portfolio de développeur, mon portfolio de mécanicien, " +
    "et mon CV en ligne, optimisé pour l'impression. " +
    "J'aime créer des outils utiles et je m'intéresse beaucoup à l'architecture logicielle. " +
    "Pour revenir pleinement au développement, j'avais besoin d'une formation pour me remettre à jour : " +
    "c'est la formation .NET Cloud Computing chez Technofutur TIC, et ce projet en est l'aboutissement. " +
    "Bike Shop Manager réunit ces deux parcours : le métier du vélo et le développement logiciel."
  );


  // ---- Slide 3 : le problème ------------------------------------------
  pres.addSection({ title: "2 · Le sujet" });
  const s3 = contentSlide(1, "2 · Le sujet", "Le problème");
  s3.addText("Un métier sans outil adapté", { placeholder: "title" });

  const problems = [
    { icon: FaCashRegister, title: "Inadaptés", detail: "Retail généraliste" },
    { icon: FaGlobeEurope, title: "Étrangers", detail: "Aucun acteur belge" },
    { icon: FaEuroSign, title: "Coûteux", detail: "Petits budgets" },
  ];
  const pGap = 0.3, pw = (8.8 - 2 * pGap) / 3, py = 1.5, cardH = 2.55, pad = 0.25;
  for (let i = 0; i < problems.length; i++) {
    const pb = problems[i];
    const px = 0.6 + i * (pw + pGap);
    s3.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: px, y: py, w: pw, h: cardH, rectRadius: 0.15,
      fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: `problem-${i + 1}` });
    s3.addShape(pres.shapes.OVAL, { x: px + pad, y: py + 0.35, w: 0.8, h: 0.8,
      fill: { color: C.accent2 }, line: { type: "none" }, objectName: `problem-${i + 1}-circle` });
    s3.addImage({ data: await icon(pb.icon), x: px + pad + 0.2, y: py + 0.55, w: 0.4, h: 0.4,
      altText: pb.title, objectName: `problem-${i + 1}-icon` });
    s3.addText(pb.title, { x: px + pad, y: py + 1.4, w: pw - 2 * pad, h: 0.5, fontSize: 24, bold: true,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `problem-${i + 1}-title` });
    s3.addText(pb.detail, { x: px + pad, y: py + 1.92, w: pw - 2 * pad, h: 0.4, fontSize: 15,
      color: C.accent4, valign: "top", margin: 0, isTextBox: true, objectName: `problem-${i + 1}-detail` });
  }

  // Field observation : links the problem to the background shown on slide 2
  const by = 4.3, bh = 0.6;
  s3.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.6, y: by, w: 8.8, h: bh, rectRadius: 0.1,
    fill: { color: C.accent3 }, line: { type: "none" }, objectName: "field-banner" });
  s3.addImage({ data: await icon(FaWrench, "#1D4ED8"), x: 0.85, y: by + (bh - 0.28) / 2, w: 0.28, h: 0.28,
    altText: "Clé de mécanicien", objectName: "field-icon" });
  s3.addText("Constaté sur le terrain", { bold: true, color: C.accent1, x: 1.3, y: by, w: 7.9, h: bh, fontSize: 13, valign: "middle", margin: 0, isTextBox: true, objectName: "field-text" });

  s3.addNotes(
    "L'idée vient de mon expérience de mécanicien et vendeur : j'ai travaillé avec plusieurs logiciels de gestion commerciale, " +
    "et certains n'étaient pas du tout adaptés au métier du cycle. J'y vois trois problèmes. " +
    "D'abord, les logiciels retail généralistes ne connaissent pas ce métier : même adaptés au vélo, comme Lightspeed ou Odoo, " +
    "ils restent des outils génériques. Il faut une suite d'outils dédiée à ses besoins spécifiques. " +
    "Ensuite, les acteurs spécialisés sont rares et étrangers : ils sont pensés d'abord pour leur pays d'origine, pas pour les spécificités belges : " +
    "les réglementations, le marché, les assurances ou la sécurité changent d'un pays à l'autre. " +
    "Enfin, les petits magasins n'ont pas le budget pour une solution sur mesure."
  );

  // ---- Slide 4 : marché et cible --------------------------------------
  const s4 = contentSlide(1, "2 · Le sujet", "Marché et cible");
  s4.addText("Aucun outil pensé pour la Belgique", { placeholder: "title" });

  // Schematic map : the tiles are staggered like the countries (NL north-east, FR south-west)
  const countries = [
    { code: "NL", name: "Pays-Bas", detail: "Cycle Software", x: 1.3 },
    { code: "BE", name: "Belgique", detail: "Aucun acteur belge", x: 0.95, target: true },
    { code: "FR", name: "France", detail: "Shifter · Lokki", x: 0.6 },
  ];
  const tw = 3.6, th = 1.0, tGap = 0.2, badge = 0.55;
  for (let i = 0; i < countries.length; i++) {
    const ct = countries[i];
    const ty = 1.5 + i * (th + tGap);
    s4.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: ct.x, y: ty, w: tw, h: th, rectRadius: 0.12,
      fill: { color: ct.target ? C.accent1 : C.background1 }, line: ct.target ? { type: "none" } : { color: C.accent5, width: 1 },
      objectName: `country-${ct.code}` });
    s4.addText(ct.code, { shape: pres.shapes.OVAL, x: ct.x + 0.22, y: ty + (th - badge) / 2, w: badge, h: badge,
      fill: { color: ct.target ? C.background1 : C.accent5 }, color: ct.target ? C.accent1 : C.text1,
      fontSize: 13, bold: true, align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: `country-${ct.code}-badge` });
    s4.addText([
      { text: ct.name, options: { fontSize: 15, bold: true, color: ct.target ? C.background1 : C.text1, breakLine: true } },
      { text: ct.detail, options: { fontSize: 12, color: ct.target ? C.accent3 : C.accent4 } },
    ], { x: ct.x + 0.95, y: ty + 0.1, w: tw - 1.1, h: th - 0.2, valign: "middle", margin: 0,
      isTextBox: true, objectName: `country-${ct.code}-text` });
  }

  // Target card
  const tc = { x: 5.3, y: 1.5, w: 4.1, h: 3.4 }, tp = 0.3;
  s4.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...tc, rectRadius: 0.15, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "target-card" });
  s4.addShape(pres.shapes.OVAL, { x: tc.x + tp, y: tc.y + 0.3, w: 0.6, h: 0.6,
    fill: { color: C.accent2 }, line: { type: "none" }, objectName: "target-circle" });
  s4.addImage({ data: await icon(FaStore), x: tc.x + tp + 0.15, y: tc.y + 0.45, w: 0.3, h: 0.3,
    altText: "Magasin", objectName: "target-icon" });
  s4.addText([
    { text: "CIBLE", options: { fontSize: 10, bold: true, color: C.accent2, charSpacing: 1, breakLine: true } },
    { text: "Magasins de vélos", options: { fontSize: 16, bold: true, color: C.text1 } },
  ], { x: tc.x + tp + 0.8, y: tc.y + 0.25, w: tc.w - 2 * tp - 0.8, h: 0.7, valign: "middle", margin: 0,
    isTextBox: true, objectName: "target-title" });
  const criteria = ["Indépendants", "De petite à moyenne taille", "En Belgique"];
  const checkIcon = await icon(FaCheckCircle, "#1D4ED8");
  for (let i = 0; i < criteria.length; i++) {
    const cy = tc.y + 1.2 + i * 0.45;
    s4.addImage({ data: checkIcon, x: tc.x + tp, y: cy + 0.08, w: 0.24, h: 0.24,
      altText: "Critère", objectName: `criterion-${i + 1}-icon` });
    s4.addText(criteria[i], { x: tc.x + tp + 0.4, y: cy, w: tc.w - 2 * tp - 0.4, h: 0.4, fontSize: 14,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `criterion-${i + 1}` });
  }
  const ny = tc.y + 2.6;
  s4.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: tc.x + tp, y: ny, w: tc.w - 2 * tp, h: 0.5, rectRadius: 0.1,
    fill: { color: C.accent3 }, line: { type: "none" }, objectName: "next-target" });
  s4.addImage({ data: await icon(FaArrowRight, "#1D4ED8"), x: tc.x + tp + 0.18, y: ny + 0.14, w: 0.22, h: 0.22,
    altText: "Ensuite", objectName: "next-target-icon" });
  s4.addText([
    { text: "Ensuite : ", options: { bold: true } },
    { text: "chaînes de magasins" },
  ], { x: tc.x + tp + 0.55, y: ny, w: tc.w - 2 * tp - 0.65, h: 0.5, fontSize: 12, color: C.accent1,
    valign: "middle", margin: 0, isTextBox: true, objectName: "next-target-text" });

  s4.addNotes(
    "Les logiciels spécialisés existent, mais chez nos voisins : Cycle Software aux Pays-Bas, Shifter et Lokki en France. " +
    "Cycle Software et Shifter sont déjà présents en Belgique, tout comme des solutions généralistes adaptées au vélo : " +
    "Lightspeed, un acteur canadien très présent chez nous, et Odoo. " +
    "Mais aucun acteur spécialisé n'est belge, ni conçu d'abord pour notre marché : Shifter, par exemple, est construit autour de la certification de caisse française NF525. " +
    "Quant à Lokki, c'est surtout un logiciel de location, avec la caisse et l'atelier en modules optionnels. " +
    "Bike Shop Manager vise donc les magasins de vélos indépendants, de petite à moyenne taille, en Belgique. " +
    "Une évolution est prévue ensuite pour les grandes chaînes de magasins, qui ont besoin de certains services personnalisés."
  );

  // ---- Slide 5 : la solution -------------------------------------------
  const s5 = contentSlide(1, "2 · Le sujet", "La solution");
  s5.addText("Un outil pensé pour le cycle", { placeholder: "title" });

  // Objective, in large on a dark band
  const ob = { x: 0.6, y: 1.5, w: 8.8, h: 1.2 };
  s5.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...ob, rectRadius: 0.15, fill: { color: C.text2 },
    line: { type: "none" }, objectName: "objective-band" });
  s5.addImage({ data: await icon(FaBullseye, "#DBEAFE"), x: ob.x + 0.35, y: ob.y + (ob.h - 0.5) / 2, w: 0.5, h: 0.5,
    altText: "Objectif", objectName: "objective-icon" });
  s5.addText([
    { text: "OBJECTIF", options: { fontSize: 10, bold: true, color: C.accent3, charSpacing: 2, breakLine: true } },
    { text: "Adapté à chaque magasin de vélos", options: { fontSize: 20, bold: true, color: C.background1 } },
  ], { x: ob.x + 1.1, y: ob.y + 0.1, w: ob.w - 1.4, h: ob.h - 0.2, valign: "middle", margin: 0,
    isTextBox: true, objectName: "objective-text" });

  // Three strengths, as open columns (no cards, to vary from slide 3). Each one answers a problem
  // of slide 3, in the same order : Inadaptés -> Métier, Étrangers -> Belge, Coûteux -> Modulaire.
  const assets = [
    { icon: FaTools, title: "Métier", detail: "Conçu sur le terrain" },
    { icon: FaMapMarkerAlt, title: "Belge", detail: "Pensé pour la Belgique" },
    { icon: FaPuzzlePiece, title: "Modulaire", detail: "Payé à la carte" },
  ];
  const aGap = 0.3, aw = (8.8 - 2 * aGap) / 3, ay = 3.0, ad = 0.7;
  for (let i = 0; i < assets.length; i++) {
    const as = assets[i];
    const ax = 0.6 + i * (aw + aGap);
    s5.addShape(pres.shapes.OVAL, { x: ax, y: ay, w: ad, h: ad, fill: { color: C.accent2 },
      line: { type: "none" }, objectName: `asset-${i + 1}-circle` });
    s5.addImage({ data: await icon(as.icon), x: ax + 0.18, y: ay + 0.18, w: 0.34, h: 0.34,
      altText: as.title, objectName: `asset-${i + 1}-icon` });
    s5.addText(as.title, { x: ax, y: ay + ad + 0.15, w: aw, h: 0.5, fontSize: 24, bold: true,
      color: C.text1, valign: "middle", margin: 0, isTextBox: true, objectName: `asset-${i + 1}-title` });
    s5.addText(as.detail, { x: ax, y: ay + ad + 0.67, w: aw, h: 0.4, fontSize: 15, color: C.accent4,
      valign: "top", margin: 0, isTextBox: true, objectName: `asset-${i + 1}-detail` });
  }

  s5.addNotes(
    "L'objectif est de développer un logiciel métier, modulaire, adapté aux besoins de chaque magasin de vélos. " +
    "Ses trois atouts répondent aux trois problèmes que je viens de présenter. " +
    "Face aux logiciels inadaptés, le métier : les outils sont conçus par quelqu'un qui a une expérience professionnelle du domaine, " +
    "et qui connaît ses contraintes métier, financières, organisationnelles et techniques. " +
    "Face aux acteurs étrangers, une solution belge, pensée dès le départ pour les spécificités de notre marché. " +
    "Face au coût, la modularité, et une tarification qui suit cette logique : un nouveau magasin démarre à petit prix, " +
    "et un plus grand magasin ajoute les modules dont il a besoin. " +
    "Enfin, la solution est multiplateforme : elle fonctionne sur téléphone et tablette, sur PC Windows, Mac ou Linux, " +
    "et sur tout système qui dispose d'un navigateur et d'une connexion internet."
  );


  // ---- Slide 6 : les fonctionnalités ------------------------------------
  const s6 = contentSlide(1, "2 · Le sujet", "Les fonctionnalités");
  s6.addText("Les fondations d'abord", { placeholder: "title" });

  // Roadmap : one column per status
  const roadmap = [
    { label: "Réalisé", color: C.accent6, items: ["Authentification", "Clientèle", "Employés et rôles"] },
    { label: "En cours", color: C.accent1, items: ["Gestion du stock"] },
    { label: "Prévu", color: C.accent2, items: ["Devis et commandes", "Livraisons et factures", "Acomptes et paiements", "Vente comptoir"] },
    { label: "Vision", color: C.accent4, items: ["Inventaire", "Montages", "Affichettes techniques", "Assurances", "Locations", "Chaînes de magasins"] },
  ];
  const rGap = 0.2, rw = (8.8 - 3 * rGap) / 4, ry = 1.5, rh = 3.4;
  for (let i = 0; i < roadmap.length; i++) {
    const col = roadmap[i];
    const rx = 0.6 + i * (rw + rGap);
    s6.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: rx, y: ry, w: rw, h: rh, rectRadius: 0.12,
      fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: `roadmap-${i + 1}` });
    // Status pill, like the "Active" / "Inactive" statuses of the frontend tables
    s6.addText(col.label, { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5, x: rx + 0.2, y: ry + 0.22,
      w: 0.5 + col.label.length * 0.09, h: 0.36, fill: { color: col.color }, color: C.background1, fontSize: 12,
      align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: `roadmap-${i + 1}-status` });
    s6.addText(col.items.map((t, k) => ({ text: t, options: { bullet: { indent: 12 }, paraSpaceAfter: 6,
      breakLine: k < col.items.length - 1 } })),
      { x: rx + 0.2, y: ry + 0.8, w: rw - 0.35, h: rh - 0.95, fontSize: 14, color: C.text1, valign: "top",
        margin: 0, isTextBox: true, objectName: `roadmap-${i + 1}-items` });
  }

  s6.addNotes(
    "Aujourd'hui, les fondations sont en place : l'authentification, la gestion de la clientèle, et la gestion des employés et des rôles. " +
    "La gestion du stock est en cours. " +
    "Ensuite vient le flux de vente : les devis, les commandes, les bons de livraison et les factures, avec les acomptes et les paiements, " +
    "ainsi que la vente comptoir. " +
    "À plus long terme : l'inventaire par comptage physique, le suivi des montages de vélos et d'accessoires avec leur lieu de stockage et leur statut, " +
    "un système de création d'affichettes avec les détails techniques des vélos, un vrai plus pour la vente, " +
    "les assurances, les locations, les entrepôts, " +
    "et enfin la gestion des chaînes de magasins."
  );

  // ---- Slide 7 : vue d'ensemble ------------------------------------------
  {
  pres.addSection({ title: "3 · Stack et architecture" });
  const s7 = contentSlide(2, "3 · Stack et architecture", "Vue d'ensemble");
  s7.addText("Un Compose pour les lier tous", { placeholder: "title" });

  // Compose frame : everything inside runs on the same Docker network
  const cf = { x: 2.1, y: 1.45, w: 7.3, h: 3.45 };
  s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...cf, rectRadius: 0.15, fill: { color: C.accent3, transparency: 50 },
    line: { color: C.accent1, width: 1.25, dashType: "dash" }, objectName: "compose-frame" });
  s7.addImage({ data: await icon(SiDocker, logoColor("#2496ED")), x: cf.x + 0.25, y: cf.y + 0.14, w: 0.28, h: 0.28,
    altText: "Logo Docker", objectName: "compose-logo" });
  s7.addText("Docker Compose  ·  réseau privé", { x: cf.x + 0.63, y: cf.y + 0.1, w: 4, h: 0.36, fontSize: 11, bold: true,
    color: C.accent1, valign: "middle", margin: 0, isTextBox: true, objectName: "compose-label" });

  // Boxes : [column, row] in a 3 x 2 grid inside the frame, plus the browser outside
  const bw = 1.95, bh = 1.05, colX = [2.35, 4.8, 7.25], rowY = [2.0, 3.6];
  const boxes = [
    { id: "client", col: 0, row: 0, name: "Client", sub: "Angular · Nginx",
      logos: [[SiAngular, logoColor("#DD0031")]] },
    { id: "api", col: 1, row: 0, name: "API", sub: ".NET 10 · Dapper", logos: [[SiDotnet, logoColor("#512BD4")]] },
    { id: "db", col: 2, row: 0, name: "Base de données", sub: "SQL Server", logos: [[FaDatabase, logoColor("#CC2927")]] },
    { id: "vault", col: 1, row: 1, name: "Vault", sub: "OpenBao · secrets", logos: [[SiOpenbao, logoColor("#1C1917")]] },
    { id: "dbinit", col: 2, row: 1, name: "DB Init", sub: "Scripts SQL", logos: [[FaScroll, logoColor("#C2410C")]] },
  ];
  const box = (b, x, y, extra = {}) => {
    s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: bw, h: bh, rectRadius: 0.1, fill: { color: C.background1 },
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
      { text: b.name, options: { fontSize: 13, bold: true, color: C.text1, breakLine: true } },
      { text: b.sub, options: { fontSize: 12, color: C.accent4 } },
    ], { x: x + 0.15, y: y + 0.55, w: bw - 0.25, h: 0.45, valign: "middle", margin: 0,
      isTextBox: true, objectName: `box-${b.id}-text` });
  }

  // Outside the frame : the browser, the only entry point
  const ox = 0.6, ow = 1.2;
  s7.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: ox, y: rowY[0], w: ow, h: bh, rectRadius: 0.1,
    fill: { color: C.background1 }, line: { color: C.accent5, width: 1 }, objectName: "box-browser" });
  s7.addImage({ data: await icon(FaDesktop, "#1D4ED8"), x: ox + (ow - 0.34) / 2, y: rowY[0] + 0.16, w: 0.34, h: 0.34,
    altText: "Navigateur", objectName: "box-browser-icon" });
  s7.addText("Navigateur", { x: ox, y: rowY[0] + 0.58, w: ow, h: 0.3, fontSize: 12, bold: true, color: C.text1,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "box-browser-text" });
  // A property of the whole stack : gray pill (like the "Inactive" status) in the frame header
  s7.addText("Pas encore d'API externe", { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5, x: cf.x + cf.w - 0.25 - 2.3,
    y: cf.y + 0.11, w: 2.3, h: 0.32, fill: { color: C.accent4 }, color: C.background1, fontSize: 11, bold: true,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "no-external-api" });

  // Arrows
  const arrow = (x, y, w, h, name, both = true) => s7.addShape(pres.shapes.LINE, { x, y, w, h, objectName: name,
    line: { color: C.accent1, width: 1.5, endArrowType: "triangle", ...(both ? { beginArrowType: "triangle" } : {}) } });
  const midY = rowY[0] + bh / 2;
  arrow(ox + ow + 0.05, midY, colX[0] - (ox + ow) - 0.1, 0, "arrow-browser-client");
  s7.addText(":8080", { x: ox + ow, y: midY - 0.2, w: colX[0] - (ox + ow), h: 0.16, fontSize: 8,
    color: C.accent4, align: "center", margin: 0, isTextBox: true, objectName: "arrow-browser-client-label" });
  arrow(colX[0] + bw + 0.05, midY, colX[1] - colX[0] - bw - 0.1, 0, "arrow-client-api");
  s7.addText("HTTPS", { x: colX[0] + bw, y: midY - 0.2, w: colX[1] - colX[0] - bw, h: 0.16, fontSize: 8,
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
  const s8 = contentSlide(2, "3 · Stack et architecture", "Clean Architecture");
  s8.addText("Le métier ne dépend de rien", { placeholder: "title" });

  // One concentric diagram for both sides : only the outer layer differs (WebApi / Presentation).
  // Dependencies point towards the center. Each ring carries a number (1 outside to 4 at the center),
  // explained by a numbered legend on the left. The legend, diagram and arguments are centered together.
  const legW = 1.75, legGap = 0.35, d = 2.8, argGap = 0.5;
  const lx = 1.03, ox = lx + legW + legGap, oy = 1.6, radii = [1.4, 0.99, 0.66, 0.33];
  const ringStyle = [
    { fill: C.background1, line: { color: C.accent5, width: 1 }, text: C.text1 },
    { fill: C.accent3, line: { type: "none" }, text: C.accent1 },
    { fill: C.accent1, line: { type: "none" }, text: C.background1 },
    { fill: C.text2, line: { type: "none" }, text: C.background1 },
  ];
  const cx = ox + d / 2, cy = oy + d / 2;
  radii.forEach((r, i) => {
    s8.addShape(pres.shapes.OVAL, { x: cx - r, y: cy - r, w: 2 * r, h: 2 * r,
      fill: { color: ringStyle[i].fill }, line: ringStyle[i].line, objectName: `ring-${i + 1}` });
    // Number on the middle of the ring band, above the center. Numbered from the center outwards
    // (Domain = 1), as the Clean Architecture is built from the business core.
    const mid = (r + (radii[i + 1] || 0)) / 2;
    s8.addText(String(radii.length - i), { x: cx - 0.2, y: cy - mid - 0.14, w: 0.4, h: 0.28, fontSize: 13, bold: true,
      color: ringStyle[i].text, align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: `ring-${i + 1}-number` });
  });
  // Numbered legend (1 = Domain at the center), vertically centered on the diagram
  const legend = [
    { name: "Domain", h: 0.3 }, { name: "AppCore", h: 0.3 }, { name: "Infrastructure", h: 0.3 },
    { name: [{ text: "WebApi (back)", options: { breakLine: true } }, { text: "Presentation (front)" }], h: 0.6 },
  ];
  const legRowGap = 0.12;
  let legY = cy - (legend.reduce((t, l) => t + l.h, 0) + legRowGap * (legend.length - 1)) / 2;
  legend.forEach((lg, i) => {
    // Names aligned on the right (towards the diagram), subtle number after them
    s8.addText(lg.name, { x: lx, y: legY, w: legW - 0.25, h: lg.h, fontSize: 11, color: C.accent4,
      align: "right", valign: "middle", margin: 0, isTextBox: true, objectName: `legend-${i + 1}-name` });
    s8.addText(String(i + 1), { x: lx + legW - 0.2, y: legY, w: 0.2, h: lg.h, fontSize: 10, color: "A8A29E",
      align: "right", valign: "middle", margin: 0, isTextBox: true, objectName: `legend-${i + 1}-number` });
    legY += lg.h + legRowGap;
  });
  s8.addText("Dépendances vers le centre", { x: ox, y: oy + d + 0.08, w: d, h: 0.3, fontSize: 11, color: C.accent4,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "dependency-rule" });

  // Three arguments, in a wider column
  const args = [
    { icon: FaExchangeAlt, title: "Flexibilité", detail: "Infra remplaçable" },
    { icon: FaVial, title: "Testabilité", detail: "Tests par couche" },
    { icon: FaClone, title: "Même logique", detail: "Back et front" },
  ];
  const gx = ox + d + argGap, gw = 2.7, gh = 0.95, gc = 0.55;
  for (let i = 0; i < args.length; i++) {
    const ag = args[i], gy = 1.75 + i * gh;
    s8.addShape(pres.shapes.OVAL, { x: gx, y: gy + 0.1, w: gc, h: gc, fill: { color: C.accent2 },
      line: { type: "none" }, objectName: `arg-${i + 1}-circle` });
    s8.addImage({ data: await icon(ag.icon), x: gx + 0.14, y: gy + 0.24, w: 0.27, h: 0.27,
      altText: ag.title, objectName: `arg-${i + 1}-icon` });
    s8.addText([
      { text: ag.title, options: { fontSize: 17, bold: true, color: C.text1, breakLine: true } },
      { text: ag.detail, options: { fontSize: 13, color: C.accent4 } },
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
  const s9 = contentSlide(2, "3 · Stack et architecture", "Le cycle d'une requête");
  s9.addText("Un chemin unique", { placeholder: "title" });

  // Snake layout : row 1 left to right, row 2 (inside the decorators) right to left, row 3 the outcome
  const colX = [1.0, 3.1, 5.2, 7.3], cw = 1.7, ch = 0.55;
  const r1 = 1.5, r2 = 3.0, r3 = 4.25;
  const chip = (id, col, y, name, sub, style = {}) => {
    const x = colX[col];
    s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: cw, h: ch, rectRadius: 0.1,
      fill: { color: style.fill || C.background1 }, line: style.line || { color: C.accent5, width: 1 },
      objectName: `chip-${id}` });
    s9.addText([
      { text: name, options: { fontSize: 12, bold: true, color: style.text || C.text1, breakLine: true } },
      { text: sub, options: { fontSize: 9, color: style.sub || C.accent4 } },
    ], { x: x + 0.05, y, w: cw - 0.1, h: ch, align: "center", valign: "middle", margin: 0,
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

  // Decorators : Logging ( Transactional ( Dispatcher ) ). Logging frame styled like the Compose frame (slide 7), in light orange (orange-100)
  s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.6, y: 2.3, w: 8.8, h: 1.6, rectRadius: 0.12,
    fill: { color: "FFEDD5", transparency: 50 }, line: { color: C.accent2, width: 1.25, dashType: "dash" }, objectName: "deco-logging" });
  s9.addText("LOGGING", { x: 0.8, y: 2.33, w: 1.1, h: 0.27, fontSize: 10, bold: true, color: C.accent2, charSpacing: 1,
    valign: "middle", margin: 0, isTextBox: true, objectName: "deco-logging-label" });
  s9.addText("Logging(Transactional(Dispatcher))", { x: 2.0, y: 2.33, w: 4.0, h: 0.27, fontSize: 10, bold: true,
    fontFace: "Consolas", color: C.accent1, align: "left", valign: "middle", margin: 0, isTextBox: true,
    objectName: "deco-signature" });
  s9.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: 0.8, y: 2.65, w: 8.4, h: 1.1, rectRadius: 0.1,
    fill: { color: C.accent3 }, line: { color: C.accent1, width: 1.25 }, objectName: "deco-transactional" });
  s9.addText("TRANSACTIONAL", { x: 1.0, y: 2.69, w: 2, h: 0.24, fontSize: 10, bold: true, color: C.accent1, charSpacing: 1,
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
  s9.addText("ou", { x: colX[1] + cw, y: r3, w: colX[2] - colX[1] - cw, h: ch, fontSize: 11, color: C.accent4,
    align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: "outcome-or" });
  chip("failure", 2, r3, "Erreur attendue", "ProblemDetails", { line: { color: C.accent2, width: 1.25 }, text: C.accent2 });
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
  const s10 = contentSlide(2, "3 · Stack et architecture", "Mes choix backend");
  s10.addText("Le contrôle avant tout", { placeholder: "title" });

  // Data table, styled like the tables of the frontend : rounded frame, gray header,
  // striped rows, the rejected alternative in a gray pill (like the "Inactive" status)
  const choices = [
    { name: "Dapper", instead: "EF Core",
      reason: "SQL maîtrisé · Performance" },
    { name: "Dispatcher maison", instead: "MediatR",
      reason: "Sans licence · Compris de l'intérieur" },
    { name: "Mappers manuels", instead: "AutoMapper",
      reason: "Sans licence · Erreurs à la compilation" },
    { name: "FluentValidation", instead: "DataAnnotations",
      reason: "Règles séparées · Asynchrone" },
  ];
  // Columns spread so the gaps between them are even, now that the reasons are short
  const tb = { x: 0.6, y: 1.5, w: 8.8 }, headH = 0.45, rowH = 0.7, pad = 0.18;
  const cols = [{ label: "Choix", x: tb.x + pad, w: 2.0 }, { label: "Plutôt que", x: 3.43, w: 1.75 },
    { label: "Pourquoi", x: 5.83, w: tb.x + tb.w - pad - 5.83 }];
  const tbH = headH + choices.length * rowH;
  s10.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...tb, h: tbH, rectRadius: 0.12, fill: { color: C.background1 },
    line: { color: C.accent5, width: 1 }, objectName: "table-frame" });
  s10.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: tb.x, y: tb.y, w: tb.w, h: headH, rectRadius: 0.12,
    fill: { color: C.accent5 }, line: { type: "none" }, objectName: "table-header" });
  s10.addShape(pres.shapes.RECTANGLE, { x: tb.x, y: tb.y + headH / 2, w: tb.w, h: headH / 2,
    fill: { color: C.accent5 }, line: { type: "none" }, objectName: "table-header-bottom" });
  cols.forEach((c, k) => s10.addText(c.label, { x: c.x, y: tb.y, w: c.w, h: headH, fontSize: 13, bold: true,
    color: C.accent4, valign: "middle", margin: 0, isTextBox: true, objectName: `table-header-${k + 1}` }));
  for (let i = 0; i < choices.length; i++) {
    const c = choices[i], y = tb.y + headH + i * rowH;
    if (i % 2 === 1) s10.addShape(pres.shapes.RECTANGLE, { x: tb.x + 0.01, y, w: tb.w - 0.02, h: rowH,
      fill: { color: "F5F5F4" }, line: { type: "none" }, objectName: `table-row-${i + 1}-stripe` });
    s10.addText(c.name, { x: cols[0].x, y, w: cols[0].w, h: rowH, fontSize: 14, bold: true, color: C.text1,
      valign: "middle", margin: 0, isTextBox: true, objectName: `table-row-${i + 1}-choice` });
    s10.addText(c.instead, { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5, x: cols[1].x, y: y + (rowH - 0.32) / 2,
      w: Math.min(cols[1].w, 0.4 + c.instead.length * 0.085), h: 0.32, fill: { color: C.accent4 }, color: C.background1,
      fontSize: 11, align: "center", valign: "middle", margin: 0, isTextBox: true, objectName: `table-row-${i + 1}-instead` });
    s10.addText(c.reason, { x: cols[2].x, y, w: cols[2].w, h: rowH, fontSize: 12, color: C.text1,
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
  const s11 = contentSlide(2, "3 · Stack et architecture", "Sécurité");
  s11.addText("Sécurisé à chaque couche", { placeholder: "title" });

  // Token flow : Angular <-> API
  const sw = 1.75, sy = 1.5, sh = 2.6, leftX = 0.6, rightX = 4.3;
  const side = async (id, x, Logo, color, name, chips) => {
    s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: sh, rectRadius: 0.12, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `side-${id}` });
    s11.addImage({ data: await icon(Logo, color), x: x + 0.15, y: sy + 0.13, w: 0.28, h: 0.28,
      altText: `Logo ${name}`, objectName: `side-${id}-logo` });
    s11.addText(name, { x: x + 0.5, y: sy + 0.1, w: sw - 0.6, h: 0.34, fontSize: 13, bold: true, color: C.text1,
      valign: "middle", margin: 0, isTextBox: true, objectName: `side-${id}-name` });
    chips.forEach(([title, sub], k) => {
      const cy = sy + 0.55 + k * 1.0;
      s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: x + 0.1, y: cy, w: sw - 0.2, h: 0.9, rectRadius: 0.08,
        fill: { color: C.accent3 }, line: { type: "none" }, objectName: `side-${id}-chip-${k + 1}` });
      s11.addText([
        { text: title, options: { fontSize: 11, bold: true, color: C.accent1, breakLine: true } },
        { text: sub, options: { fontSize: 11, color: C.text1 } },
      ], { x: x + 0.2, y: cy + 0.05, w: sw - 0.4, h: 0.8, valign: "middle", margin: 0,
        isTextBox: true, objectName: `side-${id}-chip-${k + 1}-text` });
    });
  };
  await side("angular", leftX, SiAngular, logoColor("#DD0031"), "Angular", [
    ["Access token", "En mémoire"],
    ["Intercepteur", "Refresh sur 401"],
  ]);
  await side("api", rightX, SiDotnet, logoColor("#512BD4"), "API .NET", [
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
  exchanges.forEach((ex, i) => {
    const y = 2.2 + i * 0.55;
    s11.addText(ex.label, { x: ax, y: y - 0.25, w: aw, h: 0.22, fontSize: 10, bold: true,
      color: ex.right ? C.accent1 : C.accent2, align: "center", valign: "bottom", margin: 0, isTextBox: true,
      objectName: `exchange-${i + 1}-label` });
    s11.addShape(pres.shapes.LINE, { x: ax, y, w: aw, h: 0, objectName: `exchange-${i + 1}`,
      line: { color: ex.right ? C.accent1 : C.accent2, width: 1.5,
        ...(ex.right ? { endArrowType: "triangle" } : { beginArrowType: "triangle" }) } });
  });

  // Refresh token cookie flags
  const kb = { x: 0.6, y: 4.3, w: rightX + sw - 0.6, h: 0.6 };
  s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...kb, rectRadius: 0.1, fill: { color: C.text2 },
    line: { type: "none" }, objectName: "cookie-band" });
  s11.addImage({ data: await icon(FaCookieBite, "#DBEAFE"), x: kb.x + 0.2, y: kb.y + 0.17, w: 0.26, h: 0.26,
    altText: "Cookie", objectName: "cookie-icon" });
  s11.addText("COOKIE", { x: kb.x + 0.55, y: kb.y, w: 0.75, h: kb.h, fontSize: 10, bold: true, color: C.accent3,
    charSpacing: 1, valign: "middle", margin: 0, isTextBox: true, objectName: "cookie-label" });
  let fx = kb.x + 1.35;
  for (const [flag, w] of [["HttpOnly", 0.95], ["Secure", 0.8], ["SameSite=Strict", 1.45]]) {
    s11.addText(flag, { shape: pres.shapes.ROUNDED_RECTANGLE, rectRadius: 0.5, x: fx, y: kb.y + 0.14, w, h: 0.32,
      fill: { color: C.background1 }, color: C.accent1, fontSize: 10, bold: true, align: "center", valign: "middle",
      margin: 0, isTextBox: true, objectName: `cookie-flag-${flag}` });
    fx += w + 0.12;
  }

  // Other protections
  const others = [
    { icon: FaLock, title: "Argon2id", detail: "Recommandé OWASP" },
    { icon: FaKey, title: "OpenBao", detail: "Secrets hors du code" },
    { icon: FaUserShield, title: "Rôles", detail: "API et Angular" },
  ];
  const ox = 6.35, ow = 3.05, oh = 1.0, oGap = 0.2;
  for (let i = 0; i < others.length; i++) {
    const o = others[i], y = 1.5 + i * (oh + oGap);
    s11.addShape(pres.shapes.ROUNDED_RECTANGLE, { x: ox, y, w: ow, h: oh, rectRadius: 0.12, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `protection-${i + 1}` });
    s11.addShape(pres.shapes.OVAL, { x: ox + 0.2, y: y + 0.2, w: 0.42, h: 0.42, fill: { color: C.accent2 },
      line: { type: "none" }, objectName: `protection-${i + 1}-circle` });
    s11.addImage({ data: await icon(o.icon), x: ox + 0.31, y: y + 0.31, w: 0.2, h: 0.2,
      altText: o.title, objectName: `protection-${i + 1}-icon` });
    s11.addText([
      { text: o.title, options: { fontSize: 14, bold: true, color: C.text1, breakLine: true } },
      { text: o.detail, options: { fontSize: 11, color: C.accent4 } },
    ], { x: ox + 0.8, y: y + 0.1, w: ow - 0.95, h: oh - 0.2, valign: "middle", margin: 0,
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
  const s12 = contentSlide(2, "3 · Stack et architecture", "Frontend et données");
  s12.addText("Front réactif, base relationnelle", { placeholder: "title" });

  const panel = (id, x, w, Logo, color, title) => {
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: 1.5, w, h: 3.4, rectRadius: 0.15, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `panel-${id}` });
    return icon(Logo, color).then((data) => {
      s12.addImage({ data, x: x + 0.2, y: 1.62, w: 0.32, h: 0.32, altText: `Logo ${title}`, objectName: `panel-${id}-logo` });
      s12.addText(title, { x: x + 0.62, y: 1.6, w: w - 0.8, h: 0.36, fontSize: 14, bold: true, color: C.text1,
        valign: "middle", margin: 0, isTextBox: true, objectName: `panel-${id}-title` });
    });
  };

  // Left : Angular, 2 x 3 grid of keywords
  const lp = { x: 0.6, w: 4.0 };
  await panel("front", lp.x, lp.w, SiAngular, logoColor("#DD0031"), "Angular 22");
  const features = [
    ["Signals", "État réactif"], ["Signal Forms", "Validation déclarative"],
    ["Guards", "Auth, login, rôles"], ["Composants", "Champs, recherche, dialogue"],
    ["Lazy loading", "Routes à la demande"], ["SCSS natif", "Mobile first"],
  ];
  const fw = 1.7, fh = 0.8, fGap = 0.12;
  features.forEach(([t, d], i) => {
    const x = lp.x + 0.2 + (i % 2) * (fw + 0.2), y = 2.15 + Math.floor(i / 2) * (fh + fGap);
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y, w: fw, h: fh, rectRadius: 0.08, fill: { color: C.accent3 },
      line: { type: "none" }, objectName: `feature-${i + 1}` });
    s12.addText([
      { text: t, options: { fontSize: 12, bold: true, color: C.accent1, breakLine: true } },
      { text: d, options: { fontSize: 10, color: C.text1 } },
    ], { x: x + 0.12, y, w: fw - 0.24, h: fh, valign: "middle", margin: 0, isTextBox: true, objectName: `feature-${i + 1}-text` });
  });

  // Right : simplified database schema (from Database/Diagrams/schema.dbml), colored like the roadmap of slide 6
  const rp = { x: 4.9, w: 4.5 };
  await panel("data", rp.x, rp.w, FaDatabase, logoColor("#CC2927"), "SQL Server");
  const schemas = [
    { name: "Persons", status: "réalisé", color: C.accent6,
      tables: 6, keys: ["Utilisateurs", "Clients", "Employés"] },
    { name: "Shop", status: "prévu", color: C.accent2,
      tables: 8, keys: ["Commandes", "Ventes", "Factures"] },
    { name: "Stock", status: "en cours", color: C.accent1,
      tables: 8, keys: ["Articles", "Vélos"] },
  ];
  const sw = 1.25, sGap = 0.2, sy = 2.05, shH = 0.42, sh = 1.85;
  schemas.forEach((sc, i) => {
    const x = rp.x + 0.15 + i * (sw + sGap);
    // Detail card, like the employee details of the frontend : gray header, white body
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: sh, rectRadius: 0.08, fill: { color: C.background1 },
      line: { color: C.accent5, width: 1 }, objectName: `schema-${sc.name}` });
    s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { x, y: sy, w: sw, h: shH, rectRadius: 0.08, fill: { color: C.accent5 },
      line: { type: "none" }, objectName: `schema-${sc.name}-header` });
    s12.addShape(pres.shapes.RECTANGLE, { x, y: sy + shH / 2, w: sw, h: shH / 2, fill: { color: C.accent5 },
      line: { type: "none" }, objectName: `schema-${sc.name}-header-bottom` });
    s12.addText([
      { text: sc.name, options: { fontSize: 11, bold: true, color: C.accent4, breakLine: true } },
      { text: sc.status, options: { fontSize: 10, bold: true, color: sc.color } },
    ], { x: x + 0.12, y: sy, w: sw - 0.2, h: shH, valign: "middle", margin: 0, isTextBox: true,
      objectName: `schema-${sc.name}-header-text` });
    // Summary instead of the full table list (the complete schema is in the repository)
    s12.addText([
      { text: String(sc.tables), options: { fontSize: 24, bold: true, color: C.text1, breakLine: true } },
      { text: "tables", options: { fontSize: 10, color: C.accent4, breakLine: true, paraSpaceAfter: 6 } },
      ...sc.keys.map((k, n) => ({ text: k, options: { fontSize: 11, color: C.text1, breakLine: n < sc.keys.length - 1 } })),
    ], { x: x + 0.12, y: sy + shH + 0.08, w: sw - 0.2, h: sh - shH - 0.14, valign: "top",
      margin: 0, isTextBox: true, objectName: `schema-${sc.name}-summary` });
  });
  // Shop references Persons and Stock (customers, employees, articles, bikes)
  const linkY = sy + sh / 2;
  [[0, "persons"], [1, "stock"]].forEach(([gapIndex, name]) => {
    const x = rp.x + 0.15 + (gapIndex + 1) * sw + gapIndex * sGap;
    s12.addShape(pres.shapes.LINE, { x: x + 0.02, y: linkY, w: sGap - 0.04, h: 0, objectName: `link-shop-${name}`,
      line: { color: C.accent4, width: 1.5, ...(gapIndex === 0 ? { endArrowType: "none", beginArrowType: "triangle" } : { endArrowType: "triangle" }) } });
  });

  // How the database is organized (SQL Server is required by the instructions, so no comparison with NoSQL)
  const wq = { x: rp.x + 0.15, y: 4.05, w: rp.w - 0.3, h: 0.7 };
  s12.addShape(pres.shapes.ROUNDED_RECTANGLE, { ...wq, rectRadius: 0.08, fill: { color: C.text2 },
    line: { type: "none" }, objectName: "db-organization" });
  s12.addText([
    { text: "3 schémas métier", options: { fontSize: 12, bold: true, color: C.background1, breakLine: true } },
    { text: "22 tables · 32 clés étrangères", options: { fontSize: 11, color: C.accent3 } },
  ], { x: wq.x + 0.15, y: wq.y, w: wq.w - 0.3, h: wq.h, valign: "middle", margin: 0, isTextBox: true, objectName: "db-organization-text" });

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

  await pres.writeFile({ fileName: OUT });
  await applyTheme(OUT, THEME);
  console.log("Written", path.resolve(OUT));
})().catch((e) => { console.error(e); process.exit(1); });
