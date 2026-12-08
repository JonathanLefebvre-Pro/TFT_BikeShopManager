// Génère les diagrammes de la base à partir de BikeShopManager.Infrastructure/Database/Db_Schema_*.sql :
//   - schema.dbml   -> à coller sur https://dbdiagram.io/d
//   - schema.drawio -> à ouvrir avec draw.io / diagrams.net (ou l'extension VS Code "Draw.io Integration")
//
// Usage (.NET 10, script mono-fichier) :  dotnet run docs/database/GenerateDiagrams.cs
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;

var here = Paths.ScriptDir();
var sqlDir = Path.GetFullPath(Path.Combine(here, "..", "..", "BikeShopManager.Infrastructure", "Database"));
var model = SqlParser.Parse(sqlDir, ["Db_Schema_Persons.sql", "Db_Schema_Stock.sql", "Db_Schema_Shop.sql"]);

var missing = model.Order.Except(Config.Layout.SelectMany(c => c)).ToList();
if (missing.Count > 0)
{
    Console.Error.WriteLine($"Tables absentes de Config.Layout (à ajouter dans le script) : {string.Join(", ", missing)}");
    return 1;
}

File.WriteAllText(Path.Combine(here, "schema.dbml"), Dbml.Build(model));
File.WriteAllText(Path.Combine(here, "schema.drawio"), DrawIo.Build(model));
Console.WriteLine($"{model.Tables.Count} tables, {model.Tables.Values.Sum(t => t.Fks.Count)} FK, {model.Indexes.Count} index -> schema.dbml, schema.drawio");
return 0;

// --------------------------------------------------------------------------- configuration
static class Config
{
    public static readonly Dictionary<string, (string Head, string Bg)> SchemaColors = new()
    {
        ["Persons"] = ("#3B82F6", "#EFF6FF"),
        ["Stock"] = ("#10B981", "#ECFDF5"),
        ["Shop"] = ("#F59E0B", "#FFFBEB"),
    };

    // Colonnes qui ressemblent à des clés étrangères mais n'ont PAS de contrainte FK dans le SQL.
    // Dessinées en pointillés rouges dans draw.io, annotées dans le DBML.
    public static readonly (string Table, string Col, string RefTable, string RefCol)[] ImplicitRefs =
    [
        ("Shop.OrderLines", "VatRateId", "Stock.VatRates", "Id"),
        ("Shop.SaleLines", "SaleId", "Shop.Sales", "Id"),
        ("Shop.SaleLines", "ArticleId", "Stock.Articles", "Id"),
        ("Shop.SaleLines", "BikeUnitId", "Stock.BikeUnits", "Id"),
        ("Shop.Payments", "SaleId", "Shop.Sales", "Id"),
        ("Shop.Payments", "OrderId", "Shop.Orders", "Id"),
        ("Shop.AuditLogs", "EmployeeId", "Persons.Employees", "Id"),
    ];

    // Disposition draw.io : une liste par colonne, tables empilées de haut en bas.
    public static readonly string[][] Layout =
    [
        ["Persons.Users", "Persons.Customers"],
        ["Persons.Employees", "Persons.EmployeeRoles", "Persons.Roles", "Persons.RefreshTokens"],
        ["Shop.Orders", "Shop.DeliveryNotes", "Shop.Payments", "Shop.Invoices"],
        ["Shop.OrderLines", "Shop.Sales", "Shop.SaleLines", "Shop.AuditLogs"],
        ["Stock.BikeUnits", "Stock.BikeModels", "Stock.Images", "Stock.Locations"],
        ["Stock.Articles", "Stock.Categories", "Stock.Brands", "Stock.VatRates"],
    ];
}

static class Paths
{
    public static string ScriptDir([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}

// --------------------------------------------------------------------------- modèle + parsing
record Column(string Name, string Type, bool NotNull, bool Identity, bool Unique, string? Default);
record ForeignKey(string Name, string Col, string Ref, string RefCol, bool Cascade);
record Index(bool Unique, string Name, string Table, List<string> Cols, string? Where);

class Table(string schema, string name)
{
    public string Schema { get; } = schema;
    public string Name { get; } = name;
    public string Full => $"{Schema}.{Name}";
    public List<Column> Columns { get; } = [];
    public List<string> Pk { get; set; } = [];
    public List<(string Name, List<string> Cols)> Uniques { get; } = [];
    public List<ForeignKey> Fks { get; } = [];
    public List<(string Name, string Expr)> Checks { get; } = [];
}

class Model
{
    public Dictionary<string, Table> Tables { get; } = [];
    public List<string> Order { get; } = [];
    public List<Index> Indexes { get; } = [];
    public Dictionary<string, string> Seeds { get; } = [];

    public HashSet<string> UniqueSingleCols(Table t)
    {
        var cols = t.Uniques.Where(u => u.Cols.Count == 1).Select(u => u.Cols[0]).ToHashSet();
        cols.UnionWith(t.Columns.Where(c => c.Unique).Select(c => c.Name));
        cols.UnionWith(Indexes.Where(i => i.Table == t.Full && i.Unique && i.Cols.Count == 1).Select(i => i.Cols[0]));
        return cols;
    }
}

static class SqlParser
{
    static string Ws(string s) => Regex.Replace(s, @"\s+", " ").Trim();
    static List<string> ColList(string s) => s.Split(',').Select(c => c.Trim()).ToList();

    static List<string> SplitTopLevel(string text)
    {
        var parts = new List<string>();
        var cur = new StringBuilder();
        var depth = 0;
        foreach (var ch in text)
        {
            if (ch == '(') depth++;
            if (ch == ')') depth--;
            if (ch == ',' && depth == 0) { parts.Add(cur.ToString()); cur.Clear(); }
            else cur.Append(ch);
        }
        parts.Add(cur.ToString());
        return parts.Select(Ws).Where(p => p.Length > 0).ToList();
    }

    public static Model Parse(string dir, string[] files)
    {
        var m = new Model();
        foreach (var file in files)
        {
            var sql = Regex.Replace(File.ReadAllText(Path.Combine(dir, file)), @"--[^\n]*", "");

            foreach (Match tm in Regex.Matches(sql, @"CREATE TABLE (\w+)\.(\w+)\s*\((.*?)\n\);", RegexOptions.Singleline))
            {
                var t = new Table(tm.Groups[1].Value, tm.Groups[2].Value);
                foreach (var item in SplitTopLevel(tm.Groups[3].Value))
                {
                    if (item.StartsWith("CONSTRAINT", StringComparison.OrdinalIgnoreCase))
                    {
                        var cm = Regex.Match(item, @"^CONSTRAINT (\w+) (PRIMARY KEY|UNIQUE|FOREIGN KEY|CHECK)\s*(.*)$", RegexOptions.IgnoreCase);
                        var (cname, ctype, rest) = (cm.Groups[1].Value, cm.Groups[2].Value.ToUpperInvariant(), cm.Groups[3].Value);
                        string Inner() => Regex.Match(rest, @"\((.*?)\)").Groups[1].Value;
                        switch (ctype)
                        {
                            case "PRIMARY KEY": t.Pk = ColList(Inner()); break;
                            case "UNIQUE": t.Uniques.Add((cname, ColList(Inner()))); break;
                            case "FOREIGN KEY":
                                var fm = Regex.Match(rest, @"^\((\w+)\) REFERENCES (\w+)\.(\w+)\((\w+)\)(.*)$");
                                t.Fks.Add(new ForeignKey(cname, fm.Groups[1].Value, $"{fm.Groups[2].Value}.{fm.Groups[3].Value}",
                                    fm.Groups[4].Value, fm.Groups[5].Value.Contains("CASCADE", StringComparison.OrdinalIgnoreCase)));
                                break;
                            default: t.Checks.Add((cname, rest.Trim()[1..^1].Trim())); break;
                        }
                        continue;
                    }
                    var col = Regex.Match(item, @"^(\w+)\s+([A-Za-z0-9]+(?:\s*\([^)]*\))?)\s*(.*)$");
                    var r = col.Groups[3].Value;
                    var def = Regex.Match(r, @"DEFAULT\s+(.+?)$", RegexOptions.IgnoreCase);
                    var name = col.Groups[1].Value;
                    t.Columns.Add(new Column(name,
                        col.Groups[2].Value.ToUpperInvariant().Replace(" ", ""),
                        r.Contains("NOT NULL", StringComparison.OrdinalIgnoreCase),
                        r.Contains("IDENTITY", StringComparison.OrdinalIgnoreCase),
                        Regex.IsMatch(r, @"\bUNIQUE\b", RegexOptions.IgnoreCase),
                        def.Success ? def.Groups[1].Value.Trim() : null));
                    var ck = Regex.Match(r, @"CHECK\s*\((.*)\)", RegexOptions.IgnoreCase);
                    if (ck.Success) t.Checks.Add(($"(inline {name})", ck.Groups[1].Value.Trim()));
                }
                m.Tables[t.Full] = t;
                m.Order.Add(t.Full);
            }

            foreach (Match im in Regex.Matches(sql, @"CREATE (UNIQUE )?INDEX (\w+) ON (\w+)\.(\w+)\s*\(([^)]*)\)(?:\s+WHERE ([^;]+))?;"))
                m.Indexes.Add(new Index(im.Groups[1].Success, im.Groups[2].Value, $"{im.Groups[3].Value}.{im.Groups[4].Value}",
                    ColList(im.Groups[5].Value), im.Groups[6].Success ? im.Groups[6].Value.Trim() : null));

            foreach (Match sm in Regex.Matches(sql, @"INSERT INTO (\w+)\.(\w+)\s*\([^)]*\)\s*VALUES\s*(.*?);", RegexOptions.Singleline))
                m.Seeds[$"{sm.Groups[1].Value}.{sm.Groups[2].Value}"] = Ws(sm.Groups[3].Value);
        }
        return m;
    }
}

// --------------------------------------------------------------------------- DBML (dbdiagram.io)
static class Dbml
{
    static string Default(string v) =>
        Regex.IsMatch(v, @"^-?\d+(\.\d+)?$") || v.StartsWith('\'') ? v : $"`{v}`";

    static string Key(List<string> cols) => cols.Count == 1 ? cols[0] : $"({string.Join(", ", cols)})";

    public static string Build(Model m)
    {
        var sb = new StringBuilder();
        sb.AppendLine("// Généré automatiquement par docs/database/GenerateDiagrams.cs à partir des scripts Db_Schema_*.sql");
        sb.AppendLine("// Ne pas modifier à la main : relancer `dotnet run docs/database/GenerateDiagrams.cs` après un changement de schéma.");
        sb.AppendLine("// À coller sur https://dbdiagram.io/d");
        sb.AppendLine();
        sb.AppendLine("Project BikeShopManager {");
        sb.AppendLine("  database_type: 'SQLServer'");
        sb.AppendLine("  Note: 'Base TFT_BikeShopManager_WebApi : schémas Persons, Stock et Shop'");
        sb.AppendLine("}");
        sb.AppendLine();

        foreach (var full in m.Order)
        {
            var t = m.Tables[full];
            var fkCols = t.Fks.Select(f => f.Col).ToHashSet();
            sb.AppendLine($"Table {full} [headercolor: {Config.SchemaColors[t.Schema].Head}] {{");
            foreach (var c in t.Columns)
            {
                var attrs = new List<string>();
                if (t.Pk.Count == 1 && t.Pk[0] == c.Name) attrs.Add("pk");
                if (c.Identity) attrs.Add("increment");
                attrs.Add(c.NotNull ? "not null" : "null");
                if (c.Unique) attrs.Add("unique");
                if (c.Default is not null) attrs.Add($"default: {Default(c.Default)}");
                var imp = Config.ImplicitRefs.FirstOrDefault(i => i.Table == full && i.Col == c.Name);
                if (imp.Table is not null && !fkCols.Contains(c.Name))
                    attrs.Add($"note: '⚠ pas de contrainte FK (référence attendue : {imp.RefTable}.{imp.RefCol})'");
                sb.AppendLine($"  {c.Name} {c.Type.ToLowerInvariant()} [{string.Join(", ", attrs)}]");
            }

            var idx = new List<string>();
            if (t.Pk.Count > 1) idx.Add($"    {Key(t.Pk)} [pk]");
            idx.AddRange(t.Uniques.Select(u => $"    {Key(u.Cols)} [unique, name: '{u.Name}']"));
            idx.AddRange(m.Indexes.Where(i => i.Table == full).Select(i =>
                $"    {Key(i.Cols)} [{(i.Unique ? "unique, " : "")}name: '{i.Name}'{(i.Where is null ? "" : $", note: 'WHERE {i.Where}'")}]"));
            if (idx.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("  indexes {");
                idx.ForEach(l => sb.AppendLine(l));
                sb.AppendLine("  }");
            }

            var notes = t.Checks.Select(c => $"CHECK {c.Name} : {c.Expr}").ToList();
            if (m.Seeds.TryGetValue(full, out var seed)) notes.Add($"Données initiales : {seed}");
            if (notes.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"  Note: '{string.Join("\\n", notes.Select(n => n.Replace("'", "\\'")))}'");
            }
            sb.AppendLine("}");
            sb.AppendLine();
        }

        sb.AppendLine("// ---------- Relations (contraintes FOREIGN KEY réelles)");
        foreach (var full in m.Order)
        {
            var t = m.Tables[full];
            var uniq = m.UniqueSingleCols(t);
            foreach (var f in t.Fks)
                sb.AppendLine($"Ref {f.Name}: {full}.{f.Col} {(uniq.Contains(f.Col) ? "-" : ">")} {f.Ref}.{f.RefCol}{(f.Cascade ? " [delete: cascade]" : "")}");
        }
        sb.AppendLine();

        foreach (var (schema, colors) in Config.SchemaColors)
        {
            sb.AppendLine($"TableGroup {schema} [color: {colors.Head}] {{");
            foreach (var full in m.Order.Where(f => m.Tables[f].Schema == schema)) sb.AppendLine($"  {full}");
            sb.AppendLine("}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}

// --------------------------------------------------------------------------- draw.io
record Edge(string Id, string Src, string Tgt, string Start, string End, bool Implicit, string Label);

class Page(string name, string id)
{
    public string Name { get; } = name;
    public string Id { get; } = id;
    public List<string> Cells { get; } = [];

    public string Xml()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"  <diagram id=\"{Id}\" name=\"{DrawIo.A(Name)}\">");
        sb.AppendLine("    <mxGraphModel dx=\"1600\" dy=\"900\" grid=\"1\" gridSize=\"10\" guides=\"1\" tooltips=\"1\" connect=\"1\" arrows=\"1\" fold=\"1\" page=\"0\" pageScale=\"1\" math=\"0\" shadow=\"0\">");
        sb.AppendLine("      <root>");
        sb.AppendLine($"        <mxCell id=\"{Id}-0\" />");
        sb.AppendLine($"        <mxCell id=\"{Id}-1\" parent=\"{Id}-0\" />");
        Cells.ForEach(c => sb.AppendLine("        " + c));
        sb.AppendLine("      </root>");
        sb.AppendLine("    </mxGraphModel>");
        sb.AppendLine("  </diagram>");
        return sb.ToString();
    }
}

static class DrawIo
{
    const int TableW = 330, RowH = 24, HeadH = 32, KeyW = 44, NameW = 150, TypeW = TableW - KeyW - NameW;
    const int ColGap = 110, RowGap = 50, ZonePad = 40;

    public static string A(string v) => SecurityElement.Escape(v)!;
    static int Height(Table t) => HeadH + RowH * t.Columns.Count;

    static int DrawTable(Page p, Model m, Table t, int x, int y, bool ghost = false, HashSet<string>? onlyCols = null)
    {
        var tid = $"{p.Id}-{t.Full}";
        var cols = t.Columns.Where(c => onlyCols is null || onlyCols.Contains(c.Name)).ToList();
        var fkCols = t.Fks.Select(f => f.Col).ToHashSet();
        var implicitCols = Config.ImplicitRefs.Where(i => i.Table == t.Full).Select(i => i.Col).ToHashSet();
        var uniq = m.UniqueSingleCols(t);
        var h = HeadH + RowH * cols.Count;
        var head = ghost ? "#9CA3AF" : Config.SchemaColors[t.Schema].Head;
        var fill = ghost ? "#F3F4F6" : "#FFFFFF";
        var label = $"{t.Schema}.<b>{t.Name}</b>{(ghost ? " <i>(autre schéma)</i>" : "")}";

        p.Cells.Add($"<mxCell id=\"{A(tid)}\" value=\"{A(label)}\" style=\"shape=table;startSize={HeadH};container=1;collapsible=1;" +
                    $"childLayout=tableLayout;fixedRows=1;rowLines=0;align=center;resizeLast=1;html=1;fillColor={head};fontColor=#FFFFFF;" +
                    $"strokeColor={head};swimlaneFillColor={fill};rounded=1;arcSize=4;fontSize=13;\" vertex=\"1\" parent=\"{p.Id}-1\">" +
                    $"<mxGeometry x=\"{x}\" y=\"{y}\" width=\"{TableW}\" height=\"{h}\" as=\"geometry\" /></mxCell>");

        for (var i = 0; i < cols.Count; i++)
        {
            var c = cols[i];
            var rid = $"{tid}.{c.Name}";
            var isPk = t.Pk.Contains(c.Name);
            var keys = new List<string>();
            if (isPk) keys.Add("PK");
            if (fkCols.Contains(c.Name)) keys.Add("FK");
            else if (implicitCols.Contains(c.Name)) keys.Add("FK?");
            if (uniq.Contains(c.Name) && !isPk) keys.Add("UQ");
            var isImplicit = keys.Contains("FK?");
            var nameStyle = isPk ? "fontStyle=5;" : isImplicit ? "fontStyle=2;" : "";
            var typeTxt = c.Type + (c.NotNull ? "" : " <font color='#9CA3AF'>NULL</font>") + (c.Identity ? " <font color='#9CA3AF'>IDENTITY</font>" : "");
            var bottom = isPk && t.Pk.IndexOf(c.Name) == t.Pk.Count - 1 ? 1 : 0;

            p.Cells.Add($"<mxCell id=\"{A(rid)}\" value=\"\" style=\"shape=tableRow;horizontal=0;startSize=0;swimlaneHead=0;swimlaneBody=0;" +
                        $"fillColor=none;collapsible=0;dropTarget=0;points=[[0,0.5],[1,0.5]];portConstraint=eastwest;top=0;left=0;right=0;" +
                        $"bottom={bottom};strokeColor=#D1D5DB;\" vertex=\"1\" parent=\"{A(tid)}\">" +
                        $"<mxGeometry y=\"{HeadH + i * RowH}\" width=\"{TableW}\" height=\"{RowH}\" as=\"geometry\" /></mxCell>");

            (string Val, int W, int X, string Style)[] cells =
            [
                (string.Join(" ", keys), KeyW, 0, $"fontStyle=1;fontColor={(isImplicit ? "#DC2626" : "#374151")};fontSize=10;"),
                (c.Name, NameW, KeyW, "align=left;spacingLeft=6;" + nameStyle),
                (typeTxt, TypeW, KeyW + NameW, "align=left;spacingLeft=4;fontColor=#4B5563;fontSize=11;"),
            ];
            for (var j = 0; j < cells.Length; j++)
            {
                var (val, w, cx, style) = cells[j];
                var tip = j == 1 && c.Default is not null ? $" tooltip=\"{A("DEFAULT " + c.Default)}\"" : "";
                p.Cells.Add($"<UserObject id=\"{A(rid)}.c{j}\" label=\"{A(val)}\"{tip}><mxCell style=\"shape=partialRectangle;connectable=0;" +
                            $"fillColor=none;top=0;left=0;bottom=0;right=0;overflow=hidden;whiteSpace=wrap;html=1;fontSize=12;{style}\" " +
                            $"vertex=\"1\" parent=\"{A(rid)}\"><mxGeometry x=\"{cx}\" width=\"{w}\" height=\"{RowH}\" as=\"geometry\">" +
                            $"<mxRectangle width=\"{w}\" height=\"{RowH}\" as=\"alternateBounds\" /></mxGeometry></mxCell></UserObject>");
            }
        }
        return h;
    }

    static void DrawEdge(Page p, Edge e)
    {
        var style = $"edgeStyle=entityRelationEdgeStyle;fontSize=10;html=1;startArrow={e.Start};endArrow={e.End};startFill=0;endFill=0;" +
                    "rounded=1;strokeWidth=1.5;" + (e.Implicit ? "dashed=1;strokeColor=#DC2626;fontColor=#DC2626;" : "strokeColor=#6B7280;");
        p.Cells.Add($"<mxCell id=\"{A($"{p.Id}-e-{e.Id}")}\" value=\"{A(e.Label)}\" style=\"{style}\" edge=\"1\" parent=\"{p.Id}-1\" " +
                    $"source=\"{A($"{p.Id}-{e.Src}")}\" target=\"{A($"{p.Id}-{e.Tgt}")}\"><mxGeometry relative=\"1\" as=\"geometry\" /></mxCell>");
    }

    static List<Edge> Edges(Model m, Func<string, string, bool> keep)
    {
        var res = new List<Edge>();
        foreach (var t in m.Tables.Values)
        {
            var uniq = m.UniqueSingleCols(t);
            var notNull = t.Columns.ToDictionary(c => c.Name, c => c.NotNull);
            foreach (var f in t.Fks.Where(f => keep(t.Full, f.Ref)))
                res.Add(new Edge(f.Name, $"{t.Full}.{f.Col}", $"{f.Ref}.{f.RefCol}",
                    uniq.Contains(f.Col) ? "ERzeroToOne" : "ERzeroToMany",
                    notNull[f.Col] ? "ERmandOne" : "ERzeroToOne", false, f.Cascade ? "ON DELETE CASCADE" : ""));
            foreach (var i in Config.ImplicitRefs.Where(i => i.Table == t.Full && t.Fks.All(f => f.Col != i.Col) && keep(t.Full, i.RefTable)))
                res.Add(new Edge($"implicit-{i.Table}.{i.Col}", $"{i.Table}.{i.Col}", $"{i.RefTable}.{i.RefCol}",
                    "ERzeroToMany", notNull[i.Col] ? "ERmandOne" : "ERzeroToOne", true, "FK manquante ?"));
        }
        return res;
    }

    static void Legend(Page p, int x, int y)
    {
        const string html = "<b>Légende</b><br>" +
            "<b>PK</b> clé primaire (soulignée) · <b>FK</b> clé étrangère · <b>UQ</b> unique<br>" +
            "<font color='#DC2626'><b>FK?</b> / trait rouge pointillé</font> : colonne de référence <u>sans</u> contrainte FK<br>" +
            "Pattes de corbeau : ─<b>|</b> exactement un · ─o<b>|</b> zéro ou un · ─o<b>&lt;</b> zéro ou plusieurs<br>" +
            "<font color='#9CA3AF'>NULL</font> = colonne nullable · survol d'un nom de colonne = valeur DEFAULT";
        p.Cells.Add($"<mxCell id=\"{p.Id}-legend\" value=\"{A(html)}\" style=\"rounded=1;whiteSpace=wrap;html=1;align=left;verticalAlign=top;" +
                    $"spacing=10;fillColor=#F9FAFB;strokeColor=#D1D5DB;fontSize=12;arcSize=6;\" vertex=\"1\" parent=\"{p.Id}-1\">" +
                    $"<mxGeometry x=\"{x}\" y=\"{y}\" width=\"560\" height=\"110\" as=\"geometry\" /></mxCell>");
    }

    static Page Overview(Model m)
    {
        var p = new Page("Vue d'ensemble", "all");
        var pos = new Dictionary<string, (int X, int Y)>();
        var zones = new Dictionary<string, (int X0, int Y0, int X1, int Y1)>();
        for (var ci = 0; ci < Config.Layout.Length; ci++)
        {
            int x = ci * (TableW + ColGap), y = 0;
            foreach (var full in Config.Layout[ci])
            {
                var t = m.Tables[full];
                var h = Height(t);
                pos[full] = (x, y);
                zones[t.Schema] = zones.TryGetValue(t.Schema, out var z)
                    ? (Math.Min(z.X0, x), Math.Min(z.Y0, y), Math.Max(z.X1, x + TableW), Math.Max(z.Y1, y + h))
                    : (x, y, x + TableW, y + h);
                y += h + RowGap;
            }
        }
        foreach (var (schema, (x0, y0, x1, y1)) in zones)
        {
            var (head, bg) = Config.SchemaColors[schema];
            p.Cells.Add($"<mxCell id=\"all-zone-{schema}\" value=\"Schéma {schema}\" style=\"rounded=1;whiteSpace=wrap;html=1;arcSize=2;" +
                        $"fillColor={bg};strokeColor={head};dashed=1;verticalAlign=top;align=left;spacingLeft=14;spacingTop=6;fontSize=20;" +
                        $"fontStyle=1;fontColor={head};\" vertex=\"1\" parent=\"all-1\"><mxGeometry x=\"{x0 - ZonePad}\" y=\"{y0 - ZonePad - 30}\" " +
                        $"width=\"{x1 - x0 + 2 * ZonePad}\" height=\"{y1 - y0 + 2 * ZonePad + 30}\" as=\"geometry\" /></mxCell>");
        }
        foreach (var (full, (x, y)) in pos) DrawTable(p, m, m.Tables[full], x, y);
        Edges(m, (_, _) => true).ForEach(e => DrawEdge(p, e));
        Legend(p, -ZonePad, zones.Values.Max(z => z.Y1) + ZonePad + 30);
        return p;
    }

    static Page SchemaPage(Model m, string schema)
    {
        var p = new Page($"Schéma {schema}", schema.ToLowerInvariant());
        var cols = Config.Layout.Select(c => c.Where(f => m.Tables[f].Schema == schema).ToList()).Where(c => c.Count > 0).ToList();
        var edges = Edges(m, (a, b) => m.Tables[a].Schema == schema || m.Tables[b].Schema == schema);

        // Tables d'autres schémas référencées : en gris, réduites aux colonnes utiles.
        var external = new SortedDictionary<string, HashSet<string>>();
        foreach (var e in edges)
            foreach (var r in new[] { e.Src, e.Tgt })
            {
                var dot = r.LastIndexOf('.');
                var full = r[..dot];
                if (m.Tables[full].Schema == schema) continue;
                if (!external.TryGetValue(full, out var set)) external[full] = set = [];
                set.Add(r[(dot + 1)..]);
            }

        var x = 0;
        if (external.Count > 0)
        {
            var y = 0;
            foreach (var (full, used) in external)
                y += DrawTable(p, m, m.Tables[full], x, y, ghost: true, onlyCols: used) + RowGap;
            x += TableW + ColGap;
        }
        var maxY = 0;
        foreach (var col in cols)
        {
            var y = 0;
            foreach (var full in col) y += DrawTable(p, m, m.Tables[full], x, y) + RowGap;
            maxY = Math.Max(maxY, y);
            x += TableW + ColGap;
        }
        edges.ForEach(e => DrawEdge(p, e));
        Legend(p, 0, maxY + 20);
        return p;
    }

    public static string Build(Model m)
    {
        var pages = new List<Page> { Overview(m) };
        pages.AddRange(Config.SchemaColors.Keys.Select(s => SchemaPage(m, s)));
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<!-- Généré automatiquement par docs/database/GenerateDiagrams.cs à partir des scripts Db_Schema_*.sql -->");
        sb.AppendLine("<mxfile host=\"app.diagrams.net\" agent=\"GenerateDiagrams.cs\" version=\"24.0.0\">");
        pages.ForEach(pg => sb.Append(pg.Xml()));
        sb.AppendLine("</mxfile>");
        return sb.ToString();
    }
}
