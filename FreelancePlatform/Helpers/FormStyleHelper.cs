#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace FreelancePlatform.Helpers
{
    // =====================================================================
    // SINGLE FILE: this file contains FormStyleHelper (colours, fonts,
    // window size) AND FormLayouts (the per-form layouts). Do not add a
    // separate FormLayouts.cs — delete it if it exists.
    // =====================================================================
    // =====================================================================
    // TEXT ROLES
    // ---------------------------------------------------------------------
    // Every Label gets exactly one role. The role decides font, size,
    // style and colour, so field labels can never accidentally become
    // 24 pt italic titles.
    //
    // A role can be set explicitly in the Designer with the Tag property
    // (e.g. Tag = "title", "subtitle", "field", "value", "note", "none"),
    // or in code with FormStyleHelper.SetTextRole(label, TextRole.Title).
    // Without a Tag, the role is resolved from known control names in this
    // project, then from the label text (text ending in ":" = field label).
    // =====================================================================
    public enum TextRole
    {
        Auto,
        None,           // helper leaves this label completely alone
        HeroTitle,      // WelcomeForm main title
        Title,          // main page title         -> Bold + Italic, centred
        TitleLeft,      // dashboard page title    -> Bold + Italic, not moved
        Subtitle,       // page subtitle           -> Italic, centred
        SubtitleLeft,   // dashboard subtitle      -> Italic, not moved
        Tagline,        // WelcomeForm description -> Italic
        Field,          // "Project Title:"        -> Bold
        Value,          // displayed data          -> Regular
        Note,           // "Already have an account?" -> Italic
        Section,        // "Recent Projects"       -> Bold
        AppName,        // dashboard header app name
        WelcomeText,    // dashboard "Welcome, name"
        SidebarHeading, // "Client" / "Freelancer" in the sidebar
        StatNumber,     // dashboard card number
        StatCaption     // dashboard card caption
    }

    public enum ButtonRole
    {
        Auto,
        None,       // helper leaves this button completely alone
        Primary,    // dark purple, white text
        Secondary,  // lighter purple, white text (Back / Cancel)
        Sidebar,    // dashboard navigation button
        Icon        // small icon button such as the password "eye"
    }

    // =====================================================================
    // FORM STYLE HELPER
    // ---------------------------------------------------------------------
    // Usage (one line in each form's constructor, after InitializeComponent):
    //
    //     InitializeComponent();
    //     FormStyleHelper.Apply(this);
    //
    // What this helper DOES:
    //   - one standard window size, Normal state, fixed border, no maximize
    //   - CenterScreen for main windows, CenterParent for dialogs
    //   - keeps every background image (Stretch, or Zoom for the wide
    //     Welcome illustration so it is not distorted)
    //   - one colour system and one Georgia typography hierarchy
    //   - consistent buttons, inputs and DataGridViews
    //   - small, safe alignment fixes: titles centred, field labels
    //     right-aligned with a clear gap before their input, long values
    //     wrapped instead of running off the form, dashboard card text
    //     centred inside its card
    //
    // What this helper deliberately does NOT do:
    //   - it never scales controls proportionally
    //   - it never changes Form.Font (in AutoScaleMode.Font that would
    //     trigger WinForms auto-scaling of every control)
    //   - it never renames controls, removes handlers, changes text that
    //     code reads, or touches data / SQL / business logic
    //   - it never moves a button into another control: buttons are only
    //     resized when the new bounds stay inside the parent and do not
    //     collide with any sibling
    //
    // Page layouts themselves (where panels, grids and rows sit) are
    // corrected individually in each form's Designer file.
    // =====================================================================
    public static class FormStyleHelper
    {
        // =================================================================
        // STANDARD WINDOW SIZE
        // -----------------------------------------------------------------
        // 1280 x 760 in Designer units. The Designer files in this project
        // use AutoScaleMode.Font with AutoScaleDimensions = (8F, 20F),
        // i.e. they are authored at 125 % Windows scaling. The size below
        // is converted with the same factor WinForms uses for the
        // controls, so the window and its contents always scale together.
        // =================================================================
        public static readonly Size StandardClientSize = new Size(1280, 760);

        // Designer baseline for AutoScaleMode.Font (Segoe UI 9 at 125 %).
        private static readonly SizeF DesignFontDimensions = new SizeF(8F, 20F);

        // Designer baseline for AutoScaleMode.Dpi (125 % = 120 DPI).
        private const float DesignDpi = 120F;

        // Forms opened with Show() as top-level windows. Every other form
        // is opened with ShowDialog() and is centred over its caller.
        private static readonly HashSet<string> MainWindows =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "WelcomeForm",
                "Login",
                "Register",
                "ClientDashboard",
                "FreelancerDashboard"
            };

        // TextBoxes that are used as buttons (ClientAddReviewForm).
        private static readonly HashSet<string> ButtonLikeTextBoxes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "ClientAddReviewForm.btnSubmitReview",
                "ClientAddReviewForm.txtBack"
            };

        // Labels whose role cannot be inferred from their name or text.
        // Key format: "FormClassName.controlName" or "*.controlName".
        private static readonly Dictionary<string, TextRole> RoleOverrides =
            new Dictionary<string, TextRole>(StringComparer.OrdinalIgnoreCase)
            {
                // Welcome
                { "WelcomeForm.lblTitle",       TextRole.HeroTitle },
                { "WelcomeForm.lblSubtitle",    TextRole.Subtitle },
                { "WelcomeForm.lblDescription", TextRole.Tagline },
                { "WelcomeForm.labelType",      TextRole.Note },

                // Login / Register
                { "Login.lblNoAccount",         TextRole.Note },
                { "Register.lblAlreadyAccount", TextRole.Note },

                // Pages whose title / subtitle use non-standard names
                { "PostProjectForm.lblHeading",         TextRole.Title },
                { "ClientCompletedProjectsForm.label1", TextRole.Subtitle },
                { "ClientReviewsForm.label1",           TextRole.Subtitle },
                { "*.lblAutoSubtitle",                  TextRole.Subtitle },

                // Dashboards (both client and freelancer)
                { "*.lblDashboardTitle",        TextRole.TitleLeft },
                { "*.lblDashboardSubtitle",     TextRole.SubtitleLeft },
                { "*.lblAppName",               TextRole.AppName },
                { "*.lblWelcome",               TextRole.WelcomeText },
                { "*.lblClientTitle",           TextRole.SidebarHeading },
                { "*.lblRecentProjects",        TextRole.Section },
                { "*.lblTotalProjectsCount",    TextRole.StatNumber },
                { "*.lblOngoingCount",          TextRole.StatNumber },
                { "*.lblCompletedCount",        TextRole.StatNumber },
                { "*.lblTotalProjectsText",     TextRole.StatCaption },
                { "*.lblOngoingText",           TextRole.StatCaption },
                { "*.lblCompletedText",         TextRole.StatCaption },
                { "*.lblAvaliablePRojectsText", TextRole.StatCaption },
                { "*.lblPendingProposalsText",  TextRole.StatCaption },
                { "*.lblOngoingProjectsText",   TextRole.StatCaption }
            };


        // =================================================================
        // COLOURS — one purple + blue system for the whole application
        // =================================================================
        public static class Theme
        {
            // Text
            public static readonly Color Text = Color.FromArgb(30, 27, 75);          // dark navy
            public static readonly Color TextOnDark = Color.White;

            // Primary buttons, inputs, grid headers
            public static readonly Color Primary = Color.FromArgb(72, 61, 139);      // DarkSlateBlue
            public static readonly Color PrimaryHover = Color.FromArgb(92, 80, 168);
            public static readonly Color PrimaryPressed = Color.FromArgb(56, 47, 112);

            // Secondary buttons (Back / Cancel), selected grid rows
            public static readonly Color Secondary = Color.FromArgb(106, 90, 205);   // SlateBlue
            public static readonly Color SecondaryHover = Color.FromArgb(123, 104, 238);
            public static readonly Color SecondaryPressed = Color.FromArgb(88, 74, 180);

            // Inputs
            public static readonly Color InputBack = Primary;
            public static readonly Color InputText = Color.White;

            // Dashboard
            public static readonly Color Sidebar = Primary;
            public static readonly Color SidebarHover = Secondary;
            public static readonly Color Surface = Color.FromArgb(244, 241, 255);
            public static readonly Color Card = Color.White;

            // Grids
            public static readonly Color GridBack = Color.FromArgb(244, 241, 255);
            public static readonly Color GridRow = Color.FromArgb(238, 235, 251);    // very light lavender
            public static readonly Color GridRowAlt = Color.FromArgb(247, 245, 255);
            public static readonly Color GridLine = Color.FromArgb(214, 208, 240);
            public static readonly Color GridSelection = Secondary;

            // Fallback window colour (visible only where no image is drawn)
            public static readonly Color FormBack = Color.FromArgb(233, 230, 252);
        }


        // =================================================================
        // TYPOGRAPHY — Georgia hierarchy
        // =================================================================
        public static class Fonts
        {
            public static readonly string Family = ResolveFamily();

            public static readonly Font HeroTitle = Make(28F, FontStyle.Bold | FontStyle.Italic);
            public static readonly Font Title = Make(24F, FontStyle.Bold | FontStyle.Italic);
            public static readonly Font Subtitle = Make(14F, FontStyle.Italic);
            public static readonly Font Tagline = Make(14F, FontStyle.Italic);
            public static readonly Font Field = Make(12F, FontStyle.Bold);
            public static readonly Font Value = Make(11F, FontStyle.Regular);
            public static readonly Font Note = Make(11F, FontStyle.Italic);
            public static readonly Font Section = Make(14F, FontStyle.Bold);
            public static readonly Font Input = Make(12F, FontStyle.Regular);
            public static readonly Font Button = Make(11F, FontStyle.Bold);
            public static readonly Font Option = Make(11F, FontStyle.Bold);
            public static readonly Font SidebarButton = Make(10.5F, FontStyle.Bold);
            public static readonly Font AppName = Make(18F, FontStyle.Bold | FontStyle.Italic);
            public static readonly Font WelcomeText = Make(13F, FontStyle.Italic);
            public static readonly Font SidebarHeading = Make(18F, FontStyle.Bold | FontStyle.Italic);
            public static readonly Font StatNumber = Make(22F, FontStyle.Bold);
            public static readonly Font StatCaption = Make(11F, FontStyle.Bold);
            public static readonly Font GridHeader = Make(10.5F, FontStyle.Bold);
            public static readonly Font GridCell = Make(10F, FontStyle.Regular);

            // Emoji such as the password "eye" render better in an emoji font.
            public static readonly Font Icon = MakeIconFont();

            private static Font Make(float size, FontStyle style)
            {
                return new Font(Family, size, style, GraphicsUnit.Point);
            }

            private static string ResolveFamily()
            {
                try
                {
                    foreach (FontFamily f in FontFamily.Families)
                    {
                        if (string.Equals(f.Name, "Georgia", StringComparison.OrdinalIgnoreCase))
                            return "Georgia";
                    }
                }
                catch
                {
                    // Font enumeration failed — fall through to fallback.
                }

                // Georgia ships with Windows; this is only a safety net.
                return "Times New Roman";
            }

            private static Font MakeIconFont()
            {
                try
                {
                    return new Font("Segoe UI Emoji", 11F, FontStyle.Regular, GraphicsUnit.Point);
                }
                catch
                {
                    return Make(11F, FontStyle.Regular);
                }
            }
        }


        // =================================================================
        // SPACING (Designer units, scaled at runtime)
        // =================================================================
        private const int ButtonHeight = 40;
        private const int ButtonTextPadding = 36;
        private const int PrimaryMinWidth = 130;
        private const int SecondaryMinWidth = 110;
        private const int LabelInputGap = 16;
        private const int ValueRightMargin = 24;
        private const int GridRowHeight = 32;


        // =================================================================
        // PER-CONTROL STATE
        // -----------------------------------------------------------------
        // Apply() runs once from the constructor and once more on Load
        // (to catch controls created in code after InitializeComponent).
        // This state makes every step idempotent: geometry adjustments and
        // event subscriptions happen only once per control.
        // =================================================================
        private sealed class ControlState
        {
            public bool LayoutDone;
            public bool HandlersAttached;
            public bool Clamped;
            public WeakReference<Form>? Caller;
            public bool Applied;
        }

        private static readonly ConditionalWeakTable<Control, ControlState> States =
            new ConditionalWeakTable<Control, ControlState>();

        private static ControlState StateOf(Control c)
        {
            return States.GetValue(c, _ => new ControlState());
        }


        // =================================================================
        // PUBLIC ENTRY POINT
        // =================================================================
        public static void Apply(Form form)
        {
            if (form == null)
                return;

            ControlState state = StateOf(form);
            state.Applied = true;

            EnsureIdleHook();

            // Remember the window that opened this form, so dialogs can be
            // centred over it even when ShowDialog() is called without an
            // owner (which is how this project opens its dialogs).
            if (state.Caller == null)
            {
                Form? active = Form.ActiveForm;

                if (active != null && !ReferenceEquals(active, form))
                    state.Caller = new WeakReference<Form>(active);
            }

            ApplyWindow(form);
            ApplyBackground(form);
            StyleChildren(form);
            FormLayouts.Arrange(form);

            if (!state.HandlersAttached)
            {
                state.HandlersAttached = true;
                form.Load += Form_Load;
                form.Shown += Form_Shown;
            }

            // Form already on screen (styled late by the idle check):
            // finish the job now, since Load has already happened.
            if (form.IsHandleCreated && form.Visible)
                FinishLoad(form);
        }


        // -----------------------------------------------------------------
        // ApplyStyle — the name your forms already call
        // (FormStyleHelper.ApplyStyle(this);). Same as Apply().
        // The second overload accepts and ignores any extra arguments an
        // older call might still pass, so no form file has to change.
        // -----------------------------------------------------------------
        public static void ApplyStyle(Form form)
        {
            Apply(form);
        }

        public static void ApplyStyle(Form form, params object?[] ignored)
        {
            Apply(form);
        }


        // =================================================================
        // LOAD: second pass + final size and position
        // =================================================================
        private static void Form_Load(object? sender, EventArgs e)
        {
            Form? form = sender as Form;

            if (form != null)
                FinishLoad(form);
        }

        // After the form is on screen, code may have hidden buttons
        // (e.g. Save in "view" mode) — re-centre the button bars.
        private static void Form_Shown(object? sender, EventArgs e)
        {
            Form? form = sender as Form;

            if (form != null)
                FormLayouts.Arrange(form);
        }

        private static void FinishLoad(Form form)
        {
            // Constructors may have changed things after Apply() ran
            // (e.g. MyProjectsForm sets WindowState = Maximized,
            // EditProjectForm creates its buttons in code,
            // dashboards style their grid in code).
            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;

            SetStandardSize(form);
            KeepTopLevelControlsInside(form);
            StyleChildren(form);
            FormLayouts.Arrange(form);
            PositionWindow(form);
        }


        // =================================================================
        // SAFETY NET — forms that never call ApplyStyle
        // -----------------------------------------------------------------
        // If a form (or one of its constructors) does not call ApplyStyle,
        // it is styled automatically the first time the application is
        // idle after it opens. Cheap: only checks the open forms.
        // =================================================================
        private static bool idleHooked;

        private static void EnsureIdleHook()
        {
            if (idleHooked)
                return;

            idleHooked = true;
            Application.Idle += Application_Idle;
        }

        private static void Application_Idle(object? sender, EventArgs e)
        {
            try
            {
                List<Form> open = Application.OpenForms.Cast<Form>().ToList();

                foreach (Form form in open)
                {
                    if (!form.IsDisposed && !StateOf(form).Applied)
                        Apply(form);
                }
            }
            catch
            {
                // Never let styling interrupt the application.
            }
        }


        // =================================================================
        // INTERNAL HOOKS USED BY FormLayouts
        // =================================================================
        internal static SizeF ScaleOf(Form form)
        {
            return GetScaleFactor(form);
        }

        internal static int SingleLineHeight()
        {
            return TextRenderer.MeasureText("Ag", Fonts.Input).Height;
        }

        internal static bool IsSecondaryButton(Control c)
        {
            Button? b = c as Button;

            if (b != null)
                return ResolveButtonRole(b) == ButtonRole.Secondary;

            return IsSecondaryText(c.Name, c.Text);
        }

        internal static void StyleSingleButton(Button b)
        {
            StyleButton(b);
        }


        // =================================================================
        // WINDOW
        // =================================================================
        private static void ApplyWindow(Form form)
        {
            form.MinimumSize = Size.Empty;
            form.MaximumSize = Size.Empty;

            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.MinimizeBox = true;

            form.StartPosition = IsMainWindow(form)
                ? FormStartPosition.CenterScreen
                : FormStartPosition.CenterParent;

            if (form.BackColor == SystemColors.Control)
                form.BackColor = Theme.FormBack;

            if (form.ForeColor.A == 0)
                form.ForeColor = Theme.Text;

            EnableDoubleBuffering(form);
            SetStandardSize(form);
            KeepTopLevelControlsInside(form);
        }

        private static bool IsMainWindow(Form form)
        {
            return MainWindows.Contains(form.GetType().Name);
        }

        private static void SetStandardSize(Form form)
        {
            SizeF f = GetScaleFactor(form);

            Size target = new Size(
                Scale(StandardClientSize.Width, f.Width),
                Scale(StandardClientSize.Height, f.Height));

            // Size of title bar + borders.
            Size frame = form.Size - form.ClientSize;

            if (frame.Width <= 0 || frame.Height <= 0 ||
                frame.Width > 100 || frame.Height > 200)
            {
                frame = new Size(16, 39);
            }

            Rectangle area = GetWorkingArea(form);

            Size client = new Size(
                Math.Min(target.Width, area.Width - frame.Width),
                Math.Min(target.Height, area.Height - frame.Height));

            ControlState state = StateOf(form);

            if (client != target)
            {
                // Screen is smaller than the standard window (e.g. a
                // 1366 x 768 laptop). Never shrink the controls — keep the
                // layout intact and let the user scroll instead.
                form.AutoScroll = true;
                form.AutoScrollMinSize = target;
                state.Clamped = true;
            }
            else if (state.Clamped)
            {
                form.AutoScrollMinSize = Size.Empty;
                state.Clamped = false;
            }

            if (form.ClientSize != client)
                form.ClientSize = client;
        }

        private static void PositionWindow(Form form)
        {
            Form? parent = form.Owner ?? GetCaller(form);

            bool parentUsable =
                parent != null &&
                !parent.IsDisposed &&
                parent.Visible &&
                parent.WindowState != FormWindowState.Minimized;

            Rectangle area;
            Point location;

            if (form.StartPosition == FormStartPosition.CenterParent && parentUsable)
            {
                Rectangle pb = parent!.Bounds;

                area = Screen.FromControl(parent).WorkingArea;

                location = new Point(
                    pb.Left + (pb.Width - form.Width) / 2,
                    pb.Top + (pb.Height - form.Height) / 2);
            }
            else
            {
                area = parentUsable
                    ? Screen.FromControl(parent!).WorkingArea
                    : Screen.FromPoint(Cursor.Position).WorkingArea;

                location = new Point(
                    area.Left + (area.Width - form.Width) / 2,
                    area.Top + (area.Height - form.Height) / 2);
            }

            // Keep the whole window (especially the title bar) on screen.
            location.X = Math.Max(area.Left, Math.Min(location.X, area.Right - form.Width));
            location.Y = Math.Max(area.Top, Math.Min(location.Y, area.Bottom - form.Height));

            form.StartPosition = FormStartPosition.Manual;
            form.Location = location;
        }

        // Content panels laid out for a larger (maximized) window can end
        // up partly outside the standard window. Move them back inside —
        // their internal layout is untouched.
        private static void KeepTopLevelControlsInside(Form form)
        {
            Size client = form.ClientSize;

            if (StateOf(form).Clamped)
                client = form.AutoScrollMinSize;

            foreach (Control c in form.Controls)
            {
                if (c.Dock != DockStyle.None)
                    continue;

                if (c.Right > client.Width)
                    c.Left = Math.Max(0, client.Width - c.Width);

                if (c.Bottom > client.Height)
                    c.Top = Math.Max(0, client.Height - c.Height);

                // A panel wider/taller than the window itself: trim the
                // empty part, but only when none of its fixed controls
                // would be cut off (grids are fitted separately).
                if (c is Panel && c.Right > client.Width)
                {
                    int needed = c.Controls.Cast<Control>()
                        .Where(k => !(k is DataGridView))
                        .Select(k => k.Right)
                        .DefaultIfEmpty(0)
                        .Max();

                    if (needed <= client.Width - c.Left)
                        c.Width = client.Width - c.Left;
                }

                if (c is Panel && c.Bottom > client.Height)
                {
                    int needed = c.Controls.Cast<Control>()
                        .Where(k => !(k is DataGridView))
                        .Select(k => k.Bottom)
                        .DefaultIfEmpty(0)
                        .Max();

                    if (needed <= client.Height - c.Top)
                        c.Height = client.Height - c.Top;
                }
            }
        }

        // Position of a control's client area relative to the form.
        private static Point OffsetInForm(Control c)
        {
            int x = 0;
            int y = 0;

            for (Control? p = c; p != null && !(p is Form); p = p.Parent)
            {
                x += p.Left;
                y += p.Top;
            }

            return new Point(x, y);
        }

        // The part of a container that is actually visible inside the form.
        private static Size VisibleClientSize(Control container)
        {
            Form? form = container.FindForm();

            if (form == null || ReferenceEquals(form, container))
                return container.ClientSize;

            Size formClient = StateOf(form).Clamped ? form.AutoScrollMinSize : form.ClientSize;
            Point offset = OffsetInForm(container);

            return new Size(
                Math.Min(container.ClientSize.Width, formClient.Width - offset.X),
                Math.Min(container.ClientSize.Height, formClient.Height - offset.Y));
        }

        private static Form? GetCaller(Form form)
        {
            ControlState state = StateOf(form);

            if (state.Caller != null && state.Caller.TryGetTarget(out Form? caller))
                return caller;

            return null;
        }

        private static Rectangle GetWorkingArea(Form form)
        {
            try
            {
                Form? parent = form.Owner ?? GetCaller(form);

                if (parent != null && !parent.IsDisposed && parent.Visible)
                    return Screen.FromControl(parent).WorkingArea;

                return Screen.FromPoint(Cursor.Position).WorkingArea;
            }
            catch
            {
                return Screen.PrimaryScreen != null
                    ? Screen.PrimaryScreen.WorkingArea
                    : new Rectangle(0, 0, 1366, 728);
            }
        }

        // Same factor WinForms used when it auto-scaled the controls.
        private static SizeF GetScaleFactor(Form form)
        {
            try
            {
                SizeF current = form.CurrentAutoScaleDimensions;

                switch (form.AutoScaleMode)
                {
                    case AutoScaleMode.Font:
                        if (current.Width > 0 && current.Height > 0)
                        {
                            return new SizeF(
                                current.Width / DesignFontDimensions.Width,
                                current.Height / DesignFontDimensions.Height);
                        }
                        break;

                    case AutoScaleMode.Dpi:
                        if (current.Width > 0 && current.Height > 0)
                        {
                            return new SizeF(
                                current.Width / DesignDpi,
                                current.Height / DesignDpi);
                        }
                        break;
                }
            }
            catch
            {
                // Fall through to 1:1.
            }

            return new SizeF(1F, 1F);
        }

        private static SizeF GetScaleFactor(Control c)
        {
            Form? form = c.FindForm();
            return form != null ? GetScaleFactor(form) : new SizeF(1F, 1F);
        }

        private static int Scale(int value, float factor)
        {
            return (int)Math.Round(value * factor);
        }


        // =================================================================
        // BACKGROUND IMAGES — always kept, never replaced
        // =================================================================
        private static void ApplyBackground(Form form)
        {
            if (form.BackgroundImage != null)
            {
                Image image = form.BackgroundImage;

                if (IsWideIllustration(image))
                {
                    // WelcomeForm: 2000 x 809 illustration. Stretching it to
                    // the standard window would squash the person
                    // vertically by ~50 %. Zoom keeps the proportions, and a
                    // back colour sampled from the image's flat edge makes
                    // the empty bands invisible.
                    form.BackgroundImageLayout = ImageLayout.Zoom;

                    Color edge = SampleEdgeColor(image);

                    if (edge != Color.Empty)
                        form.BackColor = edge;
                }
                else
                {
                    // 16:9 backgrounds: Stretch fills the form (~8 %
                    // vertical stretch, invisible on this artwork).
                    form.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }

            // PostProjectForm keeps its background on a full-size panel.
            // Docking that panel makes the image fill the form exactly;
            // the panel's children keep their positions.
            foreach (Control c in form.Controls)
            {
                Panel? panel = c as Panel;

                if (panel == null || panel.BackgroundImage == null)
                    continue;

                if (panel.Width >= form.ClientSize.Width * 0.9 &&
                    panel.Height >= form.ClientSize.Height * 0.9)
                {
                    panel.Dock = DockStyle.Fill;
                }

                panel.BackgroundImageLayout = IsWideIllustration(panel.BackgroundImage)
                    ? ImageLayout.Zoom
                    : ImageLayout.Stretch;
            }
        }

        private static bool IsWideIllustration(Image image)
        {
            return image.Height > 0 &&
                   (double)image.Width / image.Height > 2.0;
        }

        private static Color SampleEdgeColor(Image image)
        {
            try
            {
                Bitmap? bmp = image as Bitmap;

                if (bmp == null || bmp.Width < 4 || bmp.Height < 4)
                    return Color.Empty;

                Color c = bmp.GetPixel(2, 2);
                return Color.FromArgb(255, c.R, c.G, c.B);
            }
            catch
            {
                return Color.Empty;
            }
        }


        // =================================================================
        // CHILD CONTROLS
        // -----------------------------------------------------------------
        // Order matters: inputs and grids first (their heights change with
        // the new font), then labels (aligned against those inputs), then
        // button sizes (checked against final sibling positions).
        // =================================================================
        private static void StyleChildren(Form form)
        {
            List<Control> all = new List<Control>();
            Collect(form, all);

            foreach (Control c in all)
            {
                if (!(c is Label) && !(c is Button))
                    StyleNonLabel(form, c);
            }

            foreach (Control c in all)
            {
                Button? b = c as Button;

                if (b != null)
                    StyleButton(b);
            }

            foreach (Control c in all)
            {
                Label? l = c as Label;

                if (l != null && !(l is LinkLabel))
                    StyleLabel(form, l);
            }

            foreach (Control c in all)
            {
                Button? b = c as Button;

                if (b != null)
                    SizeButton(b);
            }

            foreach (Control c in all)
                StateOf(c).LayoutDone = true;
        }

        private static void Collect(Control parent, List<Control> list)
        {
            foreach (Control c in parent.Controls)
            {
                list.Add(c);

                // Do not walk into composite controls.
                if (c.HasChildren &&
                    !(c is DataGridView) &&
                    !(c is UpDownBase) &&
                    !(c is ComboBox) &&
                    !(c is DateTimePicker))
                {
                    Collect(c, list);
                }
            }
        }

        private static void StyleNonLabel(Form form, Control c)
        {
            if (c is DataGridView)
            {
                StyleGrid((DataGridView)c);

                if (!StateOf(c).LayoutDone)
                    FitInsideParent(c);
            }
            else if (c is TextBox && IsButtonLikeTextBox(form, (TextBox)c))
            {
                StyleButtonLikeTextBox((TextBox)c);
            }
            else if (c is TextBoxBase)
            {
                StyleTextInput((TextBoxBase)c);
            }
            else if (c is ComboBox)
            {
                StyleComboBox((ComboBox)c);
            }
            else if (c is DateTimePicker)
            {
                StyleDatePicker((DateTimePicker)c);
            }
            else if (c is ListBox)
            {
                StyleListBox((ListBox)c);
            }
            else if (c is RadioButton || c is CheckBox)
            {
                c.Font = Fonts.Option;
                c.ForeColor = IsInSidebar(c) ? Theme.TextOnDark : Theme.Text;
                c.BackColor = Color.Transparent;
            }
            else if (c is GroupBox)
            {
                c.Font = Fonts.Field;
                c.ForeColor = Theme.Text;
            }
            else if (c is Panel)
            {
                StylePanel((Panel)c);
            }
        }


        // A grid wider or taller than the visible part of its container is
        // narrowed / shortened to fit (columns re-flow automatically).
        private static void FitInsideParent(Control c)
        {
            Control? parent = c.Parent;

            if (parent == null || c.Dock != DockStyle.None)
                return;

            SizeF f = GetScaleFactor(c);
            int margin = Scale(8, f.Width);
            Size visible = VisibleClientSize(parent);

            int maxWidth = visible.Width - c.Left - margin;
            int maxHeight = visible.Height - c.Top - margin;

            if (c.Width > maxWidth && maxWidth >= Scale(200, f.Width))
                c.Width = maxWidth;

            if (c.Height > maxHeight && maxHeight >= Scale(120, f.Height))
                c.Height = maxHeight;
        }


        // =================================================================
        // PANELS
        // =================================================================
        private static void StylePanel(Panel panel)
        {
            EnableDoubleBuffering(panel);

            string name = panel.Name;

            if (string.Equals(name, "pnlSidebar", StringComparison.OrdinalIgnoreCase))
            {
                panel.BackColor = Theme.Sidebar;
            }
            else if (string.Equals(name, "pnlMainContent", StringComparison.OrdinalIgnoreCase))
            {
                panel.BackColor = Theme.Surface;
            }
            else if (panel.Parent != null &&
                     string.Equals(panel.Parent.Name, "pnlMainContent", StringComparison.OrdinalIgnoreCase) &&
                     panel.BorderStyle != BorderStyle.None)
            {
                // Dashboard statistic card.
                panel.BackColor = Theme.Card;
            }

            if (panel.ForeColor.A == 0)
                panel.ForeColor = Theme.Text;
        }

        private static bool IsInSidebar(Control c)
        {
            for (Control? p = c.Parent; p != null; p = p.Parent)
            {
                if (string.Equals(p.Name, "pnlSidebar", StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }


        // =================================================================
        // INPUTS
        // =================================================================
        private static void StyleTextInput(TextBoxBase box)
        {
            box.Font = Fonts.Input;
            box.BackColor = Theme.InputBack;   // also for ReadOnly boxes
            box.ForeColor = Theme.InputText;
            box.BorderStyle = BorderStyle.FixedSingle;

            TextBox? tb = box as TextBox;

            if (tb != null && tb.Multiline && tb.ScrollBars == ScrollBars.None)
                tb.ScrollBars = ScrollBars.Vertical;
        }

        private static void StyleComboBox(ComboBox combo)
        {
            combo.Font = Fonts.Input;
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = Theme.InputBack;
            combo.ForeColor = Theme.InputText;
        }

        private static void StyleDatePicker(DateTimePicker picker)
        {
            // CustomDateTimePicker paints itself with these values.
            picker.Font = Fonts.Input;
            picker.BackColor = Theme.InputBack;
            picker.ForeColor = Theme.InputText;

            picker.CalendarFont = Fonts.Value;
            picker.CalendarForeColor = Theme.Text;
            picker.CalendarMonthBackground = Color.White;
            picker.CalendarTitleBackColor = Theme.Primary;
            picker.CalendarTitleForeColor = Color.White;
            picker.CalendarTrailingForeColor = Color.Gray;

            picker.Invalidate();
        }

        private static void StyleListBox(ListBox list)
        {
            list.Font = Fonts.Input;
            list.BackColor = Theme.InputBack;
            list.ForeColor = Theme.InputText;
            list.BorderStyle = BorderStyle.FixedSingle;
        }

        private static bool IsButtonLikeTextBox(Form form, TextBox box)
        {
            return ButtonLikeTextBoxes.Contains(form.GetType().Name + "." + box.Name);
        }

        // ClientAddReviewForm uses TextBoxes as its Submit / Back buttons.
        // Until they are changed to Buttons in the Designer, make them look
        // and behave like buttons (no typing, hand cursor, centred text).
        private static void StyleButtonLikeTextBox(TextBox box)
        {
            bool secondary = IsSecondaryText(box.Name, box.Text);

            box.ReadOnly = true;
            box.Cursor = Cursors.Hand;
            box.TextAlign = HorizontalAlignment.Center;
            box.BorderStyle = BorderStyle.None;
            box.Font = Fonts.Button;
            box.BackColor = secondary ? Theme.Secondary : Theme.Primary;
            box.ForeColor = Color.White;
            box.Text = box.Text.Trim();
        }


        // =================================================================
        // BUTTONS
        // =================================================================
        public static void SetButtonRole(Button button, ButtonRole role)
        {
            button.Tag = role.ToString().ToLowerInvariant();
        }

        private static ButtonRole ResolveButtonRole(Button b)
        {
            ButtonRole tagged = ParseTag<ButtonRole>(b.Tag);

            if (tagged != ButtonRole.Auto)
                return tagged;

            if (IsInSidebar(b))
                return ButtonRole.Sidebar;

            string text = b.Text.Trim();

            if (text == "👁" ||
                string.Equals(b.Name, "btnShowPassword", StringComparison.OrdinalIgnoreCase) ||
                (b.FindForm() is Form f && f.GetType().Name == "Register" &&
                 string.Equals(b.Name, "button2", StringComparison.OrdinalIgnoreCase)))
            {
                return ButtonRole.Icon;
            }

            if (IsSecondaryText(b.Name, text))
                return ButtonRole.Secondary;

            return ButtonRole.Primary;
        }

        private static bool IsSecondaryText(string name, string text)
        {
            string t = text.Trim();

            return string.Equals(name, "btnBack", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, "btnCancel", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, "txtBack", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(t, "Back", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(t, "Cancel", StringComparison.OrdinalIgnoreCase);
        }

        private static void StyleButton(Button b)
        {
            ButtonRole role = ResolveButtonRole(b);

            if (role == ButtonRole.None)
                return;

            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.ForeColor = Color.White;

            // Tidy visible text only ("show all" -> "Show All", "Back " -> "Back").
            b.Text = TidyButtonText(b.Text);

            switch (role)
            {
                case ButtonRole.Primary:
                    b.Font = Fonts.Button;
                    b.BackColor = Theme.Primary;
                    b.FlatAppearance.MouseOverBackColor = Theme.PrimaryHover;
                    b.FlatAppearance.MouseDownBackColor = Theme.PrimaryPressed;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                    break;

                case ButtonRole.Secondary:
                    b.Font = Fonts.Button;
                    b.BackColor = Theme.Secondary;
                    b.FlatAppearance.MouseOverBackColor = Theme.SecondaryHover;
                    b.FlatAppearance.MouseDownBackColor = Theme.SecondaryPressed;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                    break;

                case ButtonRole.Sidebar:
                    b.Font = Fonts.SidebarButton;
                    b.BackColor = Theme.Sidebar;
                    b.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
                    b.FlatAppearance.MouseDownBackColor = Theme.PrimaryPressed;
                    b.TextAlign = ContentAlignment.MiddleLeft;
                    b.Padding = new Padding(Scale(12, GetScaleFactor(b).Width), 0, 0, 0);
                    break;

                case ButtonRole.Icon:
                    b.Font = Fonts.Icon;
                    b.BackColor = Theme.InputBack;
                    b.FlatAppearance.MouseOverBackColor = Theme.PrimaryHover;
                    b.FlatAppearance.MouseDownBackColor = Theme.PrimaryPressed;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                    break;
            }
        }

        private static string TidyButtonText(string text)
        {
            string t = text.Trim();

            if (t.Length > 0 && t == t.ToLowerInvariant() && t.Any(char.IsLetter))
            {
                t = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(t);
            }

            return t;
        }

        // Consistent height and enough width for the text — but only when
        // the new bounds stay inside the parent and hit no other control.
        private static void SizeButton(Button b)
        {
            ControlState state = StateOf(b);

            if (state.LayoutDone)
                return;

            ButtonRole role = ResolveButtonRole(b);

            if (role == ButtonRole.Icon)
            {
                AlignIconButton(b);
                return;
            }

            if (role != ButtonRole.Primary && role != ButtonRole.Secondary)
                return;

            SizeF f = GetScaleFactor(b);

            int textWidth = TextRenderer.MeasureText(b.Text, b.Font).Width;
            int minWidth = Scale(role == ButtonRole.Primary ? PrimaryMinWidth : SecondaryMinWidth, f.Width);

            int width = Math.Max(minWidth, textWidth + Scale(ButtonTextPadding, f.Width));

            int height = Scale(ButtonHeight, f.Height);

            Rectangle original = b.Bounds;
            Point centre = new Point(original.Left + original.Width / 2, original.Top + original.Height / 2);

            Rectangle[] candidates =
            {
                CentredRect(centre, width, height),
                CentredRect(centre, original.Width, height),
                CentredRect(centre, width, original.Height)
            };

            foreach (Rectangle r in candidates)
            {
                if (r == original)
                    return;

                if (FitsAmongSiblings(b, r))
                {
                    b.Bounds = r;
                    return;
                }
            }
        }

        // Password "eye" buttons: same height as their textbox, placed just
        // to the right of it (or inside its right end if there is no room),
        // so they never cover the typed text.
        private static void AlignIconButton(Button b)
        {
            Control? parent = b.Parent;

            if (parent == null)
                return;

            TextBoxBase? box = null;
            int bestDistance = int.MaxValue;

            foreach (Control c in parent.Controls)
            {
                TextBoxBase? candidate = c as TextBoxBase;

                if (candidate == null)
                    continue;

                bool sameRow = candidate.Top < b.Bottom && candidate.Bottom > b.Top;

                if (!sameRow)
                    continue;

                int distance = candidate.Bounds.IntersectsWith(b.Bounds)
                    ? 0
                    : Math.Abs(b.Left - candidate.Right);

                if (distance < bestDistance)
                {
                    box = candidate;
                    bestDistance = distance;
                }
            }

            if (box == null || bestDistance > 60)
                return;

            SizeF f = GetScaleFactor(b);
            int height = box.Height;
            int width = Math.Max(height + Scale(10, f.Width), Scale(36, f.Width));

            Rectangle outside = new Rectangle(box.Right + Scale(6, f.Width), box.Top, width, height);
            Rectangle inside = new Rectangle(box.Right - width, box.Top, width, height);

            b.Bounds = FitsAmongSiblings(b, outside) ? outside : inside;
        }

        private static Rectangle CentredRect(Point centre, int width, int height)
        {
            return new Rectangle(centre.X - width / 2, centre.Y - height / 2, width, height);
        }

        private static bool FitsAmongSiblings(Control c, Rectangle r)
        {
            Control? parent = c.Parent;

            if (parent == null)
                return true;

            Rectangle area = new Rectangle(Point.Empty, parent.ClientSize);

            if (!area.Contains(r))
                return false;

            foreach (Control sibling in parent.Controls)
            {
                if (ReferenceEquals(sibling, c))
                    continue;

                if (sibling.Width <= 0 || sibling.Height <= 0)
                    continue;

                if (sibling.Bounds.IntersectsWith(r))
                    return false;
            }

            return true;
        }


        // =================================================================
        // LABELS
        // =================================================================
        public static void SetTextRole(Label label, TextRole role)
        {
            label.Tag = role.ToString().ToLowerInvariant();
        }

        private static TextRole ResolveTextRole(Form form, Label l)
        {
            TextRole tagged = ParseTag<TextRole>(l.Tag);

            if (tagged != TextRole.Auto)
                return tagged;

            TextRole mapped;

            if (RoleOverrides.TryGetValue(form.GetType().Name + "." + l.Name, out mapped))
                return mapped;

            if (RoleOverrides.TryGetValue("*." + l.Name, out mapped))
                return mapped;

            string name = l.Name;

            if (string.Equals(name, "lblTitle", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "lblHeading", StringComparison.OrdinalIgnoreCase))
            {
                return TextRole.Title;
            }

            if (string.Equals(name, "lblSubtitle", StringComparison.OrdinalIgnoreCase))
                return TextRole.Subtitle;

            if (name.EndsWith("Value", StringComparison.OrdinalIgnoreCase))
                return TextRole.Value;

            if (l.Text.Trim().EndsWith(":"))
                return TextRole.Field;

            return TextRole.Value;
        }

        private static void StyleLabel(Form form, Label l)
        {
            TextRole role = ResolveTextRole(form, l);

            if (role == TextRole.None)
                return;

            ControlState state = StateOf(l);
            bool firstTime = !state.LayoutDone;

            // Geometry before restyling — used to find the row's input.
            Rectangle before = l.Bounds;
            Control? rowTarget = firstTime && role == TextRole.Field
                ? FindRowTarget(form, l, before)
                : null;

            bool onDark = IsInSidebar(l);
            l.ForeColor = onDark ? Theme.TextOnDark : Theme.Text;

            switch (role)
            {
                case TextRole.HeroTitle:
                    l.Font = Fonts.HeroTitle;
                    l.Text = l.Text.Trim();
                    if (firstTime) CentreHorizontally(l);
                    break;

                case TextRole.Title:
                    l.Font = Fonts.Title;
                    l.Text = l.Text.Trim();
                    if (firstTime) CentreHorizontally(l);
                    break;

                case TextRole.TitleLeft:
                    l.Font = Fonts.Title;
                    l.Text = l.Text.Trim();
                    break;

                case TextRole.Subtitle:
                    l.Font = Fonts.Subtitle;
                    l.Text = l.Text.Trim();
                    if (firstTime) CentreHorizontally(l);
                    break;

                case TextRole.SubtitleLeft:
                    l.Font = Fonts.Subtitle;
                    l.Text = l.Text.Trim();
                    break;

                case TextRole.Tagline:
                    l.Font = Fonts.Tagline;
                    if (firstTime) CentreHorizontally(l);
                    break;

                case TextRole.Field:
                    l.Font = Fonts.Field;
                    l.Text = TidyFieldText(l.Text);
                    if (firstTime) AlignFieldLabel(l, before, rowTarget);
                    break;

                case TextRole.Value:
                    l.Font = Fonts.Value;
                    if (firstTime) LimitWidthToParent(l);
                    break;

                case TextRole.Note:
                    l.Font = Fonts.Note;
                    break;

                case TextRole.Section:
                    l.Font = Fonts.Section;
                    l.Text = l.Text.Trim();
                    break;

                case TextRole.AppName:
                    l.Font = Fonts.AppName;
                    break;

                case TextRole.WelcomeText:
                    l.Font = Fonts.WelcomeText;
                    if (firstTime) LimitWidthToParent(l);
                    break;

                case TextRole.SidebarHeading:
                    l.Font = Fonts.SidebarHeading;
                    l.ForeColor = Theme.TextOnDark;
                    if (firstTime) KeepCentred(l);
                    break;

                case TextRole.StatNumber:
                    l.Font = Fonts.StatNumber;
                    if (firstTime) KeepCentred(l);
                    break;

                case TextRole.StatCaption:
                    l.Font = Fonts.StatCaption;
                    if (firstTime) KeepCentred(l);
                    break;
            }
        }

        // "  Password :" -> "Password:"
        private static string TidyFieldText(string text)
        {
            string t = text.Trim();

            if (t.EndsWith(":"))
                t = t.TrimEnd(':').TrimEnd() + ":";

            return t;
        }

        private static Size MeasuredSize(Label l)
        {
            return l.AutoSize ? l.PreferredSize : l.Size;
        }

        private static void CentreHorizontally(Label l)
        {
            Control? parent = l.Parent;

            if (parent == null)
                return;

            if (!l.AutoSize)
            {
                // Fixed-size label: keep it inside its container and
                // centre the text inside it.
                int available = VisibleClientSize(parent).Width;

                if (l.Width > available)
                    l.Width = available;

                if (l.Right > available)
                    l.Left = Math.Max(0, (available - l.Width) / 2);

                l.TextAlign = ContentAlignment.MiddleCenter;
                return;
            }

            int width = MeasuredSize(l).Width;
            l.Left = Math.Max(0, (parent.ClientSize.Width - width) / 2);
        }

        // Dashboard card text and the sidebar heading stay centred even
        // when code changes the text later (e.g. counts loaded from SQL).
        private static void KeepCentred(Label l)
        {
            CentreHorizontally(l);

            ControlState state = StateOf(l);

            if (!state.HandlersAttached)
            {
                state.HandlersAttached = true;
                l.TextChanged += (s, e) => CentreHorizontally(l);
                l.FontChanged += (s, e) => CentreHorizontally(l);
            }
        }

        // Long values (descriptions, bios) wrap inside the parent instead
        // of running past the right edge of the form.
        private static void LimitWidthToParent(Label l)
        {
            Control? parent = l.Parent;

            if (parent == null || !l.AutoSize)
                return;

            int max = VisibleClientSize(parent).Width - l.Left - Scale(ValueRightMargin, GetScaleFactor(l).Width);

            if (max >= 60)
                l.MaximumSize = new Size(max, 0);
        }

        // Field label: right-aligned against its input with a clear gap,
        // and vertically centred on single-line inputs.
        private static void AlignFieldLabel(Label l, Rectangle before, Control? target)
        {
            if (!l.AutoSize)
                return;

            SizeF f = GetScaleFactor(l);
            Size size = MeasuredSize(l);

            int right = target != null
                ? target.Left - Scale(LabelInputGap, f.Width)
                : before.Right;

            l.Left = Math.Max(Scale(4, f.Width), right - size.Width);

            if (target == null)
                return;

            bool singleLine =
                (target is TextBox && !((TextBox)target).Multiline) ||
                target is ComboBox ||
                target is DateTimePicker ||
                target is RadioButton ||
                target is Label;

            int targetHeight = target is Label
                ? MeasuredSize((Label)target).Height
                : target.Height;

            l.Top = singleLine
                ? target.Top + (targetHeight - size.Height) / 2
                : target.Top + Scale(2, f.Height);
        }

        // The input (or value label) that sits to the right of a field
        // label on the same row.
        private static Control? FindRowTarget(Form form, Label label, Rectangle labelBounds)
        {
            Control? parent = label.Parent;

            if (parent == null)
                return null;

            Control? best = null;
            int bestDistance = int.MaxValue;

            int rowTop = labelBounds.Top - 10;
            int rowBottom = labelBounds.Bottom + 10;

            foreach (Control c in parent.Controls)
            {
                if (ReferenceEquals(c, label))
                    continue;

                bool candidate =
                    c is TextBoxBase ||
                    c is ComboBox ||
                    c is DateTimePicker ||
                    c is ListBox ||
                    c is RadioButton ||
                    (c is Label && ResolveTextRole(form, (Label)c) == TextRole.Value);

                if (!candidate)
                    continue;

                if (c.Left < labelBounds.Left + labelBounds.Width / 2)
                    continue;

                int cTop = c.Top;
                int cBottom = c.Top + Math.Min(Math.Max(c.Height, 1), 50);

                bool sameRow = cTop < rowBottom && cBottom > rowTop;

                if (!sameRow)
                    continue;

                int distance = c.Left - labelBounds.Right;

                if (distance < bestDistance)
                {
                    best = c;
                    bestDistance = distance;
                }
            }

            return best;
        }


        // =================================================================
        // DATAGRIDVIEW
        // -----------------------------------------------------------------
        // Safe to call again from form code after re-binding a grid.
        // Column names, DataPropertyName values, visibility, formats and
        // ReadOnly are never changed.
        // =================================================================
        public static void StyleGrid(DataGridView grid)
        {
            if (grid == null)
                return;

            SizeF f = GetScaleFactor(grid);

            EnableDoubleBuffering(grid);

            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.BackgroundColor = Theme.GridBack;
            grid.GridColor = Theme.GridLine;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToResizeRows = false;

            // Read-only grids should not show the empty "new row".
            if (grid.ReadOnly)
                grid.AllowUserToAddRows = false;

            // Header
            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = Theme.Primary;
            header.ForeColor = Color.White;
            header.SelectionBackColor = Theme.Primary;
            header.SelectionForeColor = Color.White;
            header.Font = Fonts.GridHeader;
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            header.WrapMode = DataGridViewTriState.True;
            header.Padding = new Padding(Scale(6, f.Width), Scale(6, f.Height), Scale(6, f.Width), Scale(6, f.Height));
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Rows
            DataGridViewCellStyle cell = grid.DefaultCellStyle;
            cell.BackColor = Theme.GridRow;
            cell.ForeColor = Theme.Text;
            cell.SelectionBackColor = Theme.GridSelection;
            cell.SelectionForeColor = Color.White;
            cell.Font = Fonts.GridCell;
            cell.WrapMode = DataGridViewTriState.False;
            cell.Padding = new Padding(Scale(6, f.Width), 0, Scale(6, f.Width), 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.GridRowAlt;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Text;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.GridSelection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            int rowHeight = Scale(GridRowHeight, f.Height);
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.Height = rowHeight;

            foreach (DataGridViewRow row in grid.Rows)
                row.Height = rowHeight;

            // Remove per-column font / colour overrides from the Designer
            // so every grid uses the same typography. Formats are kept.
            foreach (DataGridViewColumn col in grid.Columns)
                ResetColumnStyle(col);

            SizeGridColumns(grid);

            ControlState state = StateOf(grid);

            if (!state.HandlersAttached)
            {
                state.HandlersAttached = true;

                // Grids bound with DataSource (dashboards, My Projects,
                // Find Freelancers) only get their columns at runtime.
                grid.DataBindingComplete += Grid_DataBindingComplete;
                grid.ColumnAdded += Grid_ColumnAdded;
            }
        }

        private static void Grid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView? grid = sender as DataGridView;

            if (grid == null)
                return;

            int rowHeight = grid.RowTemplate.Height;

            foreach (DataGridViewRow row in grid.Rows)
                row.Height = rowHeight;

            SizeGridColumns(grid);
        }

        private static void Grid_ColumnAdded(object? sender, DataGridViewColumnEventArgs e)
        {
            ResetColumnStyle(e.Column);
        }

        private static void ResetColumnStyle(DataGridViewColumn col)
        {
            col.DefaultCellStyle.Font = null;
            col.HeaderCell.Style.Font = null;

            if (col.DefaultCellStyle.ForeColor.A == 0)
                col.DefaultCellStyle.ForeColor = Color.Empty;
        }

        // Each column is sized by what it contains — not blindly evenly.
        // Columns fill the grid in proportion to FillWeight but never get
        // narrower than MinimumWidth; when the minimums do not fit, the
        // grid shows a horizontal scrollbar instead of crushing columns.
        public static void SizeGridColumns(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0)
                return;

            SizeF f = GetScaleFactor(grid);

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible)
                    continue;

                ColumnKind kind = ClassifyColumn(col);

                float weight;
                int minimum;

                switch (kind)
                {
                    case ColumnKind.Id: weight = 50; minimum = 60; break;
                    case ColumnKind.Short: weight = 75; minimum = 95; break;
                    case ColumnKind.Date: weight = 90; minimum = 115; break;
                    case ColumnKind.Money: weight = 90; minimum = 115; break;
                    case ColumnKind.Name: weight = 130; minimum = 130; break;
                    case ColumnKind.Email: weight = 170; minimum = 180; break;
                    case ColumnKind.Title: weight = 170; minimum = 160; break;
                    case ColumnKind.Long: weight = 220; minimum = 180; break;
                    default: weight = 100; minimum = 110; break;
                }

                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                col.MinimumWidth = Math.Max(2, Scale(minimum, f.Width));
                col.FillWeight = weight;
            }

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private enum ColumnKind { Default, Id, Short, Date, Money, Name, Email, Title, Long }

        private static ColumnKind ClassifyColumn(DataGridViewColumn col)
        {
            string key = ((col.Name ?? "") + " " + (col.DataPropertyName ?? "") + " " + (col.HeaderText ?? ""))
                .ToLowerInvariant();

            string name = col.Name ?? "";

            if (name.EndsWith("Id", StringComparison.Ordinal) || name.EndsWith("ID", StringComparison.Ordinal))
                return ColumnKind.Id;

            if (key.Contains("matched") || key.Contains("status") ||
                key.Contains("progress") || key.Contains("rating"))
                return ColumnKind.Short;

            if (key.Contains("description") || key.Contains("comment") ||
                key.Contains("message") || key.Contains("skill") ||
                key.Contains("url") || key.Contains("bio") ||
                key.Contains("expertise") || key.Contains("interest"))
                return ColumnKind.Long;

            if (key.Contains("email"))
                return ColumnKind.Email;

            if (key.Contains("date") || key.Contains("deadline") || key.Contains("completion"))
                return ColumnKind.Date;

            if (key.Contains("amount") || key.Contains("budget") ||
                key.Contains("price") || key.Contains("cost"))
                return ColumnKind.Money;

            if (key.Contains("title") || key.Contains("project"))
                return ColumnKind.Title;

            if (key.Contains("freelancer") || key.Contains("client") ||
                key.Contains("name") || key.Contains("company"))
                return ColumnKind.Name;

            return ColumnKind.Default;
        }


        // =================================================================
        // UTILITIES
        // =================================================================
        private static T ParseTag<T>(object? tag) where T : struct
        {
            if (tag is T)
                return (T)tag;

            if (tag is string text && !string.IsNullOrWhiteSpace(text))
            {
                T parsed;

                if (Enum.TryParse(text.Replace("-", "").Replace("_", "").Trim(), true, out parsed))
                    return parsed;
            }

            return default(T); // Auto
        }

        // Reduces flicker when large background images repaint.
        private static void EnableDoubleBuffering(Control c)
        {
            try
            {
                PropertyInfo? p = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);

                if (p != null)
                    p.SetValue(c, true, null);
            }
            catch
            {
                // Purely cosmetic — ignore.
            }
        }
    }


    // =====================================================================
    // FORM LAYOUTS
    // ---------------------------------------------------------------------
    // One explicit, hand-designed layout per form, written for the
    // standard window (FormStyleHelper.StandardClientSize).
    //
    // Controls are found by their EXISTING Designer names. Nothing is
    // renamed, no event handler is touched, and a control that does not
    // exist is simply skipped — so a missing or renamed control can never
    // crash the application.
    //
    // This is NOT proportional scaling: every position below was chosen
    // for that specific form (rows, grids, button bars, dashboard cards).
    // All numbers are Designer units and are converted with the same
    // factor WinForms uses for the controls.
    //
    // FormStyleHelper calls Arrange() automatically — forms do not call
    // this class directly.
    // =====================================================================
    internal static class FormLayouts
    {
        private static readonly Dictionary<string, Action<LayoutContext>> Layouts =
            new Dictionary<string, Action<LayoutContext>>(StringComparer.OrdinalIgnoreCase)
            {
                // Phase 1 — entry
                { "WelcomeForm", Welcome },
                { "Login", Login },
                { "Register", Register },

                // Client
                { "ClientDashboard", ClientDashboard },
                { "PostProjectForm", PostProject },
                { "MyProjectsForm", MyProjects },
                { "ProjectDetailsForm", ProjectDetails },
                { "EditProjectForm", EditProject },
                { "FreelancersForm", Freelancers },
                { "FreelancerProfileForm", FreelancerProfile },
                { "ReceivedProposalsForm", ReceivedProposals },
                { "ProposalDetailsForm", ProposalDetails },
                { "ClientOngoingProjectForm", ClientOngoingProjects },
                { "ClientOngoingProjectDetailsForm", ClientOngoingProjectDetails },
                { "ClientCompletedProjectsForm", ClientCompletedProjects },
                { "ClientCompletedProjectDetailsForm", ClientCompletedProjectDetails },
                { "ClientReviewsForm", ClientReviews },
                { "ClientAddReviewForm", ClientAddReview },
                { "ClientViewReviewForm", ClientViewReview },
                { "ClientMyProfileForm", ClientMyProfile },

                // Freelancer
                { "FreelancerDashboard", FreelancerDashboard },
                { "AvailableProjectsForm", AvailableProjects },
                { "ProjectViewDetailsForm", ProjectViewDetails },
                { "SubmitProposalForm", SubmitProposal },
                { "MyProposalForm", MyProposals },
                { "OngoingProjectsForm", OngoingProjects },
                { "PortfolioForm", Portfolio },
                { "PortfolioItemsForm", PortfolioItem },
                { "FreelancerReviewsForms", FreelancerReviews },
                { "FreelancerMyProfileForm", FreelancerMyProfile }
            };

        public static bool Has(Form form)
        {
            return form != null && Layouts.ContainsKey(form.GetType().Name);
        }

        public static void Arrange(Form form)
        {
            Action<LayoutContext>? layout;

            if (form == null || !Layouts.TryGetValue(form.GetType().Name, out layout))
                return;

            try
            {
                layout(new LayoutContext(form));
            }
            catch (Exception ex)
            {
                // A layout problem must never stop the application.
                System.Diagnostics.Debug.WriteLine("FormLayouts: " + form.Name + ": " + ex);
            }
        }


        // Shared positions (Designer units)
        private const int TitleY = 22;
        private const int SubtitleY = 76;
        private const int ContentY = 136;
        private const int BottomBarY = 664;

        // Standard list page: title, subtitle, wide grid, button bar.
        private static void ListPage(LayoutContext c, string panel, string title, string? subtitle,
                                     string grid, params string[] buttons)
        {
            c.Page(panel);
            c.CenterLabel(title, TitleY);

            if (subtitle != null)
                c.CenterLabel(subtitle, SubtitleY);

            c.Grid(grid, 50, ContentY, 1180, 500);
            c.ButtonRow(BottomBarY, buttons);
        }


        // =================================================================
        // PHASE 1 — WELCOME / LOGIN / REGISTER
        // =================================================================

        // The illustration fills the left ~60 %; all text sits on the right.
        private static void Welcome(LayoutContext c)
        {
            c.Box("pnlMain", 770, 120, 480, 520);

            c.FixedLabel("lblDescription", 0, 0, 480, 84, ContentAlignment.MiddleCenter);
            c.FixedLabel("lblTitle", 0, 124, 480, 64, ContentAlignment.MiddleCenter);

            c.SetText("lblSubtitle", "Connect. Collaborate. Complete.");
            c.FixedLabel("lblSubtitle", 0, 190, 480, 36, ContentAlignment.MiddleCenter);

            c.ButtonRow(258, "btnCreateAccount");

            c.SetText("labelType", "Already have an account?");
            c.Inline(330, 44,
                LayoutContext.Item("labelType"),
                LayoutContext.Gap(12),
                LayoutContext.Item("btnLogin"));
        }

        // Card centred in the open middle area of the desk background.
        private static void Login(LayoutContext c)
        {
            c.Box("pnlLogin", 290, 150, 700, 430);

            c.CenterLabel("lblTitle", 6);

            c.Rows(250, 330, 92, 26,
                LayoutContext.Row("lblUsername", "txtUsername"),
                LayoutContext.Row("lblPassword", "textBox1", extra: "btnShowPassword"));

            c.ButtonRow(214, "btnLogin", "btnBack");

            c.SetText("lblNoAccount", "Don't have an account?");
            c.Inline(292, 44,
                LayoutContext.Item("lblNoAccount"),
                LayoutContext.Gap(12),
                LayoutContext.Item("btnRegister"));
        }

        // Form column sits in the open area between the two illustrations.
        private static void Register(LayoutContext c)
        {
            c.Box("panel1", 440, 0, 660, 760);

            c.CenterLabel("lblTitle", 10);

            int y = c.Rows(250, 320, 70, 14,
                LayoutContext.Row("lblFullName", "txtFullName"),
                LayoutContext.Row("lblUsername", "txtUsername"),
                LayoutContext.Row("lblEmail", "txtEmail"),
                LayoutContext.Row("lblPhoneNumber", "txtPhoneNumber"),
                LayoutContext.Row("lblPassword", "txtPassword", extra: "btnShowPassword"),
                LayoutContext.Row("lblConfirmPassword", "txtConfirmPassword", extra: "button2"));

            // Account type: label + two radio buttons on one row.
            c.RadioRow(250, y, "lblAccountType", "rbFreelancer", "rbClient", 170);

            // Conditional panels share the same space and the same grid.
            c.Box("pnlFreelancerFields", 0, 404, 660, 196);
            c.Box("pnlClientFields", 0, 404, 660, 196);

            c.RowsIn("pnlFreelancerFields", 250, 320, 0, 12,
                LayoutContext.Row("label3", "textBio"),
                LayoutContext.Row("label4", "txtExpertise"),
                LayoutContext.Row("label5", "txtInterests"),
                LayoutContext.Row("lblSkills", "clbSkills", height: 66));

            c.RowsIn("pnlClientFields", 250, 320, 0, 12,
                LayoutContext.Row("label1", "txtCompanyName"),
                LayoutContext.Row("label2", "textBox1"));

            c.ButtonRow(610, "btnRegister", "btnBack");

            c.SetText("lblAlreadyAccount", "Already have an account?");
            c.Inline(668, 42,
                LayoutContext.Item("lblAlreadyAccount"),
                LayoutContext.Gap(12),
                LayoutContext.Item("btnLogin"));
        }


        // =================================================================
        // DASHBOARDS
        // =================================================================
        private static void Dashboard(LayoutContext c, string[] sidebarButtons, bool hasQuickPost)
        {
            // Header strip
            c.Box("pnlHeader", 30, 8, 1220, 72);
            c.LeftLabel("lblAppName", 12, 18);
            c.RightLabel("lblWelcome", 1208, 24);

            // Sidebar
            c.Box("pnlSidebar", 30, 88, 250, 652);
            c.CenterLabel("lblClientTitle", 16);

            int y = 72;

            foreach (string name in sidebarButtons)
            {
                if (name == "btnLogout")
                    continue;

                c.SidebarButton(name, 10, y, 230, 44);
                y += 50;
            }

            c.SidebarButton("btnLogout", 10, 590, 230, 44);

            // Main content
            c.Box("pnlMainContent", 296, 88, 954, 652);
            c.LeftLabel("lblDashboardTitle", 28, 16);
            c.LeftLabel("lblDashboardSubtitle", 30, 68);

            if (hasQuickPost)
                c.ButtonAt("btnQuickPostProject", 954 - 28 - 230, 26, 230);

            // Three equal statistic cards
            string[] cards = { "pnlTotalProjects", "pnlOngoingProjects", "pnlCompletedProjects" };

            for (int i = 0; i < cards.Length; i++)
            {
                c.Box(cards[i], 28 + i * (283 + 24), 118, 283, 120);
                c.CenterAllLabelsInCard(cards[i], 16, 74);
            }

            c.LeftLabel("lblRecentProjects", 28, 258);
            c.Grid("dgvRecentProjects", 28, 296, 898, 330);
        }

        private static void ClientDashboard(LayoutContext c)
        {
            Dashboard(c, new[]
            {
                "btnDashboard", "btnPostProject", "btnMyProjects", "btnFreelancers",
                "btnProposals", "btnOngoing", "btnCompleted", "btnReviews",
                "btnProfile", "btnLogout"
            }, true);
        }

        private static void FreelancerDashboard(LayoutContext c)
        {
            c.SetText("lblAvaliablePRojectsText", "Available Projects");

            Dashboard(c, new[]
            {
                "btnDashboard", "btnAvailableProjects", "btnMyProposals",
                "btnOngoingProjects", "btnCompletedProjects", "btnPortfolio",
                "btnReview", "btnProfile", "btnLogout"
            }, false);
        }


        // =================================================================
        // CLIENT — PROJECTS
        // =================================================================
        private static void PostProject(LayoutContext c)
        {
            c.Page("pnlPostProject");
            c.CenterLabel("lblHeading", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(500, 480, 140, 18,
                LayoutContext.Row("lblProjectTitle", "txtProjectTitle"),
                LayoutContext.Row("lblDescription", "rtbDescription", height: 110),
                LayoutContext.Row("lblBudget", "txtBudget"),
                LayoutContext.Row("lblDeadline", "dtpDeadline"),
                LayoutContext.Row("lblRequiredSkills", "clbSkills", height: 130));

            c.ButtonRow(620, "btnPostProject", "btnCancel");
        }

        private static void MyProjects(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.ButtonRowUniform(136, 150, "btnAll", "btnOpen", "btnOngoing", "btnCompleted");

            c.Grid("dgvProjects", 50, 196, 1180, 440);

            c.SetText("btnEdit", "Edit Project");
            c.SetText("btnDelete", "Delete Project");
            c.ButtonRow(BottomBarY, "btnViewDetails", "btnEdit", "btnDelete", "btnBack");
        }

        private static void ProjectDetails(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(460, 640, 146, 20,
                LayoutContext.Row("lblProjectTitleText", "lblProjectTitle"),
                LayoutContext.Row("lblDescriptionText", "lblDescription", height: 170),
                LayoutContext.Row("lblBudgetText", "lblBudget"),
                LayoutContext.Row("lblDeadlineText", "lblDeadline"),
                LayoutContext.Row("lblStatusText", "label12"));

            c.ButtonRow(BottomBarY, "btnBack");
        }

        private static void EditProject(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(500, 480, 146, 20,
                LayoutContext.Row("lblProjectTitle", "txtTitle"),
                LayoutContext.Row("label2", "richtxtDescription", height: 120),
                LayoutContext.Row("label3", "textBox1"),
                LayoutContext.Row("lblDeadline", "dtpDeadline"),
                LayoutContext.Row("label5", "cmbStatus"));

            // btnUpdate / btnCancel are created in EditProjectForm.cs.
            c.ButtonRow(620, "btnUpdate", "btnCancel");
        }


        // =================================================================
        // CLIENT — FREELANCERS / PROPOSALS
        // =================================================================
        private static void Freelancers(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Inline(136, 40,
                LayoutContext.Item("lblSearch"),
                LayoutContext.Gap(16),
                LayoutContext.Item("txtSearch", 420),
                LayoutContext.Gap(16),
                LayoutContext.Item("btnSearch"),
                LayoutContext.Gap(12),
                LayoutContext.Item("btnShowAll"));

            c.Grid("dgvFreelancers", 50, 196, 1180, 440);
            c.ButtonRow(BottomBarY, "btnViewProfile", "btnBack");
        }

        private static void FreelancerProfile(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(460, 640, 146, 18,
                LayoutContext.Row("lblFullName", "lblFullNameValue"),
                LayoutContext.Row("lblEmail", "lblEmailValue"),
                LayoutContext.Row("lblBio", "lblBioValue", height: 100),
                LayoutContext.Row("lblExpertise", "lblExpertiseValue", height: 64),
                LayoutContext.Row("lblInterests", "lblInterestsValue", height: 64),
                LayoutContext.Row("lblSkills", "lblSkillValue", height: 64));

            c.ButtonRow(BottomBarY, "btnBack");
        }

        private static void ReceivedProposals(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Inline(136, 40,
                LayoutContext.Item("lblProject"),
                LayoutContext.Gap(16),
                LayoutContext.Item("cmbProjects", 560));

            c.Grid("dgvProposals", 50, 196, 1180, 440);
            c.ButtonRow(BottomBarY, "btnViewProposalDetails", "btnAccept", "btnReject", "btnBack");
        }

        private static void ProposalDetails(LayoutContext c)
        {
            Control page = c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "View the full proposal sent by the freelancer");
            c.CenterLabel("lblAutoSubtitle", SubtitleY);

            c.Rows(460, 640, 146, 20,
                LayoutContext.Row("lblProject", "lblProjectValue"),
                LayoutContext.Row("lblProposedAmount", "lblAmountValue"),
                LayoutContext.Row("lblProposalMessage", "txtMessage", height: 150),
                LayoutContext.Row("lblEstimatedCompletion", "lblEstimatedValue"),
                LayoutContext.Row("lblSubmissionDate", "lblSubmissionValue"),
                LayoutContext.Row("lblStatus", "lblStatusValue"));

            c.ButtonRow(BottomBarY, "btnBack");
        }


        // =================================================================
        // CLIENT — ONGOING / COMPLETED
        // =================================================================
        private static void ClientOngoingProjects(LayoutContext c)
        {
            ListPage(c, "pnlOngoingProjects", "lblTitle", "lblSubtitle",
                     "dgvOngoingProjects", "btnViewDetails", "btnBack");
        }

        private static void ClientOngoingProjectDetails(LayoutContext c)
        {
            Control page = c.Page("panel1");
            c.CenterLabel("lblTitle", 16);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "Track the progress of this project");
            c.CenterLabel("lblAutoSubtitle", 66);

            c.ReadOnly("txtProjectTitle", "txtDescription", "txtFreelancer", "txtEmail",
                       "txtAgreedAmount", "txtAssignedDate", "txtStartDate", "txtDeadline",
                       "txtProgress", "txtStatus");

            c.Rows(470, 560, 116, 12,
                LayoutContext.Field("Project Title:", "txtProjectTitle"),
                LayoutContext.Field("Description:", "txtDescription", height: 84),
                LayoutContext.Field("Freelancer:", "txtFreelancer"),
                LayoutContext.Field("Email:", "txtEmail"),
                LayoutContext.Field("Agreed Amount:", "txtAgreedAmount"),
                LayoutContext.Field("Assigned Date:", "txtAssignedDate"),
                LayoutContext.Field("Start Date:", "txtStartDate"),
                LayoutContext.Field("Deadline:", "txtDeadline"),
                LayoutContext.Field("Progress:", "txtProgress"),
                LayoutContext.Field("Status:", "txtStatus"));

            c.ButtonRow(BottomBarY, "btnBack");
        }

        private static void ClientCompletedProjects(LayoutContext c)
        {
            c.ColumnHeader("dgvCompletedProjects", "colStatus", "Status");
            c.ColumnHeader("dgvCompletedProjects", "colCompletionDate", "Completion Date");
            c.SetText("lblTitle", "Completed Projects");

            ListPage(c, "pnlClientCompletedProject", "lblTitle", "label1",
                     "dgvCompletedProjects", "btn", "btnBack");
        }

        private static void ClientCompletedProjectDetails(LayoutContext c)
        {
            Control page = c.Page("pnlCompletedProjectDetails");
            c.CenterLabel("lblTitle", 16);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "Details of this completed project");
            c.CenterLabel("lblAutoSubtitle", 66);

            c.ReadOnly("txtProjectTitle", "txtDescription", "txtFreelancer", "txtAgreedAmount",
                       "txtAssignedDate", "txtStartDate", "txtDeadline", "txtCompletionDate",
                       "txtStatus");

            c.Rows(470, 560, 120, 14,
                LayoutContext.Field("Project Title:", "txtProjectTitle"),
                LayoutContext.Field("Description:", "txtDescription", height: 90),
                LayoutContext.Field("Freelancer:", "txtFreelancer"),
                LayoutContext.Field("Agreed Amount:", "txtAgreedAmount"),
                LayoutContext.Field("Assigned Date:", "txtAssignedDate"),
                LayoutContext.Field("Start Date:", "txtStartDate"),
                LayoutContext.Field("Deadline:", "txtDeadline"),
                LayoutContext.Field("Completion Date:", "txtCompletionDate"),
                LayoutContext.Field("Status:", "txtStatus"));

            c.ButtonRow(BottomBarY, "btnBack");
        }


        // =================================================================
        // CLIENT — REVIEWS / PROFILE
        // =================================================================
        private static void ClientReviews(LayoutContext c)
        {
            c.SetText("label1", "Rate and review freelancers for your completed projects");

            ListPage(c, "pnlClientReview", "lblTitle", "label1",
                     "dgvReviews", "btnAddReview", "btnViewReview", "btnBack");
        }

        private static void ClientAddReview(LayoutContext c)
        {
            Control page = c.Page("pnlClientAddReview");
            c.CenterLabel("lblTitle", TitleY);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "Rate the freelancer for this completed project");
            c.CenterLabel("lblAutoSubtitle", SubtitleY);

            c.ReadOnly("txtProject", "txtFreelancer");

            // "Submit Review" and "Back" are TextBoxes in the Designer.
            // Real buttons are shown in their place; clicking them raises
            // the original TextBox Click handlers, so the code is unchanged.
            c.ProxyButton("btnSubmitReview", "btnSubmitReviewProxy");
            c.ProxyButton("txtBack", "btnBackProxy");

            c.Rows(480, 520, 150, 22,
                LayoutContext.Field("Project:", "txtProject"),
                LayoutContext.Field("Freelancer:", "txtFreelancer"),
                LayoutContext.Field("Rating:", "cmbRating"),
                LayoutContext.Field("Comment:", "txtComment", height: 150));

            c.ButtonRow(620, "btnSubmitReviewProxy", "btnBackProxy");
        }

        private static void ClientViewReview(LayoutContext c)
        {
            Control page = c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "Your review for this freelancer");
            c.CenterLabel("lblAutoSubtitle", SubtitleY);

            c.Rows(480, 520, 150, 22,
                LayoutContext.Field("Project:", "txtProject"),
                LayoutContext.Field("Freelancer:", "txtFreelancer"),
                LayoutContext.Field("Rating:", "txtRating"),
                LayoutContext.Field("Comment:", "txtComment", height: 130),
                LayoutContext.Field("Review Date:", "txtReviewDate"));

            c.ButtonRow(BottomBarY, "btnBack");
        }

        private static void ClientMyProfile(LayoutContext c)
        {
            c.Page("pnlClientProfile");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(500, 460, 156, 26,
                LayoutContext.Field("Full Name:", "txtFullName"),
                LayoutContext.Field("Email:", "txtEmail"),
                LayoutContext.Field("Phone Number:", "txtPhoneNumber"),
                LayoutContext.Field("Company Name:", "txtCompanyName"),
                LayoutContext.Field("Address:", "txtAddrees"));

            c.ButtonRow(560, "btnSaveChanges", "btnBack");
        }


        // =================================================================
        // FREELANCER
        // =================================================================
        private static void AvailableProjects(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Inline(136, 40,
                LayoutContext.Item("lblFilter"),
                LayoutContext.Gap(12),
                LayoutContext.Item("cmbProjectFilter", 240),
                LayoutContext.Gap(44),
                LayoutContext.Item("lblSearch"),
                LayoutContext.Gap(12),
                LayoutContext.Item("txtSearch", 320),
                LayoutContext.Gap(12),
                LayoutContext.Item("btnSearch"));

            c.Grid("dgvProjects", 50, 196, 1180, 440);
            c.ButtonRow(BottomBarY, "btnViewDetails", "btnBack");
        }

        private static void ProjectViewDetails(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(460, 640, 146, 18,
                LayoutContext.Row("lblProjectTitle", "lblProjectTitleValue"),
                LayoutContext.Row("lblDescription", "lblDescriptionValue", height: 150),
                LayoutContext.Row("lblBudget", "lblBugdetValue"),
                LayoutContext.Row("lblDeadline", "lblDeadlineValue"),
                LayoutContext.Row("lblDatePosted", "lblDatePostedValue"),
                LayoutContext.Row("lblStatus", "lblStatusValue"));

            c.ButtonRow(BottomBarY, "btnSubmitProposal", "btnBack");
        }

        private static void SubmitProposal(LayoutContext c)
        {
            c.Page("panel1");
            c.CenterLabel("lblTitle", TitleY);
            c.CenterLabel("lblSubtitle", SubtitleY);

            c.Rows(500, 480, 146, 22,
                LayoutContext.Row("lblProject", "lblProjectValue"),
                LayoutContext.Row("lblBudget", "lblBudgetValue"),
                LayoutContext.Row("lblProposedAmount", "txtProposedAmount"),
                LayoutContext.Row("lblProposalMessage", "rtbProposalMessage", height: 130),
                LayoutContext.Row("lblEstimatedCompletion", "customDateTimePicker1"));

            c.ButtonRow(630, "btnsubmit", "btnBack");
        }

        private static void MyProposals(LayoutContext c)
        {
            c.ColumnHeader("dgvProposals", "colProposedAmount", "Proposed Amount");

            ListPage(c, "panel1", "lblTitle", "lblSubtitle",
                     "dgvProposals", "btnViewDetails", "btnBack");
        }

        private static void OngoingProjects(LayoutContext c)
        {
            c.ColumnHeader("dgvOngoingProjects", "colStartDate", "Start Date");

            ListPage(c, "panel1", "lblTitle", "lblSubtitle",
                     "dgvOngoingProjects", "btnViewDetails", "btnBack");
        }

        private static void Portfolio(LayoutContext c)
        {
            ListPage(c, "pnlPortfolio", "lblTitle", "lblSubtitle",
                     "dgvPortfolio", "btnAdd", "btnView", "btnEdit", "btnDelete", "btnBack");
        }

        private static void PortfolioItem(LayoutContext c)
        {
            c.Page("pnlPortfolioItem");
            c.CenterLabel("lblTitle", TitleY);

            c.Rows(500, 480, 120, 24,
                LayoutContext.Row("lblProjectTitle", "txtTitle"),
                LayoutContext.Row("lblDescription", "txtDescription", height: 130),
                LayoutContext.Row("lblProjectUrl", "txtProjectUrl"),
                LayoutContext.Row("lblCompletionDate", "customDateTimePicker1"));

            c.ButtonRow(560, "btnSave", "btnBack");
        }

        private static void FreelancerReviews(LayoutContext c)
        {
            c.SetText("lblSubTitle", "View feedback from your clients");

            ListPage(c, "pnlReviews", "lblTitle", "lblSubTitle",
                     "dgvReviews", "btnBack");
        }

        private static void FreelancerMyProfile(LayoutContext c)
        {
            Control page = c.Page("pnlMyProfile");
            c.CenterLabel("lblTitle", 16);
            c.EnsureSubtitle(page, "lblAutoSubtitle", "View and update your profile information");
            c.CenterLabel("lblAutoSubtitle", 66);

            c.SetText("btnSave", "Save Changes");

            c.Rows(480, 520, 120, 14,
                LayoutContext.Field("Full Name:", "txtFullName"),
                LayoutContext.Field("Email:", "txtEmail"),
                LayoutContext.Field("Bio:", "txtBio", height: 80),
                LayoutContext.Field("Expertise:", "txtExpertise", height: 56),
                LayoutContext.Field("Interests:", "txtInterests", height: 56),
                LayoutContext.Field("Skills:", "clbSkills", height: 120));

            c.ButtonRow(BottomBarY, "btnSave", "btnBack");
        }
    }


    // =====================================================================
    // LAYOUT CONTEXT — small helpers used by the layouts above
    // =====================================================================
    internal sealed class LayoutContext
    {
        private static readonly ConditionalWeakTable<Control, object> Hooked =
            new ConditionalWeakTable<Control, object>();

        public readonly Form Form;
        private readonly float fx;
        private readonly float fy;

        public LayoutContext(Form form)
        {
            Form = form;

            SizeF f = FormStyleHelper.ScaleOf(form);
            fx = f.Width;
            fy = f.Height;
        }

        // ---------------------------------------------------------------
        // Units
        // ---------------------------------------------------------------
        public int X(int v) { return (int)Math.Round(v * fx); }
        public int Y(int v) { return (int)Math.Round(v * fy); }

        private int DesignY(int px) { return (int)Math.Round(px / fy); }

        // ---------------------------------------------------------------
        // Lookup
        // ---------------------------------------------------------------
        public Control? Get(string? name)
        {
            if (string.IsNullOrEmpty(name))
                return null;

            Control[] found = Form.Controls.Find(name, true);
            return found.Length > 0 ? found[0] : null;
        }

        // A control counts as present unless code has hidden it
        // (checked once the form is on screen).
        private bool Present(Control c)
        {
            return !Form.Visible || c.Visible;
        }

        // ---------------------------------------------------------------
        // Rows / items
        // ---------------------------------------------------------------
        public sealed class RowSpec
        {
            public string? LabelName;
            public string? LabelText;
            public string InputName = "";
            public int Height;
            public string? Extra;
        }

        public static RowSpec Row(string label, string input, int height = 0, string? extra = null)
        {
            return new RowSpec { LabelName = label, InputName = input, Height = height, Extra = extra };
        }

        // Row whose label does not exist in the Designer: it is created.
        public static RowSpec Field(string text, string input, int height = 0)
        {
            return new RowSpec { LabelName = "lblAuto_" + input, LabelText = text, InputName = input, Height = height };
        }

        public sealed class ItemSpec
        {
            public string? Name;
            public int Width;     // 0 = natural width
            public int GapWidth;  // used when Name is null
        }

        public static ItemSpec Item(string name, int width = 0)
        {
            return new ItemSpec { Name = name, Width = width };
        }

        public static ItemSpec Gap(int width)
        {
            return new ItemSpec { GapWidth = width };
        }

        // ---------------------------------------------------------------
        // Containers
        // ---------------------------------------------------------------

        // The page's main content panel fills the whole client area.
        public Control Page(string panelName)
        {
            Control? panel = Get(panelName);

            if (panel == null)
                return Form;

            if (panel.Dock != DockStyle.Fill)
            {
                panel.Dock = DockStyle.None;
                panel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                panel.Bounds = new Rectangle(0, 0,
                    X(FormStyleHelper.StandardClientSize.Width),
                    Y(FormStyleHelper.StandardClientSize.Height));
            }

            return panel;
        }

        public void Box(string name, int x, int y, int w, int h)
        {
            Control? c = Get(name);

            if (c == null)
                return;

            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            c.Bounds = new Rectangle(X(x), Y(y), X(w), Y(h));
        }

        public void Grid(string name, int x, int y, int w, int h)
        {
            Box(name, x, y, w, h);

            DataGridView? grid = Get(name) as DataGridView;

            if (grid != null)
                FormStyleHelper.SizeGridColumns(grid);
        }

        // ---------------------------------------------------------------
        // Text
        // ---------------------------------------------------------------
        public void SetText(string name, string text)
        {
            Control? c = Get(name);

            if (c != null && c.Text != text)
                c.Text = text;
        }

        public void ColumnHeader(string gridName, string columnName, string header)
        {
            DataGridView? grid = Get(gridName) as DataGridView;

            if (grid != null && grid.Columns.Contains(columnName))
                grid.Columns[columnName].HeaderText = header;
        }

        public void ReadOnly(params string[] names)
        {
            foreach (string name in names)
            {
                TextBoxBase? box = Get(name) as TextBoxBase;

                if (box != null)
                {
                    box.ReadOnly = true;
                    box.BackColor = FormStyleHelper.Theme.InputBack;
                }
            }
        }

        // ---------------------------------------------------------------
        // Labels
        // ---------------------------------------------------------------
        public void CenterLabel(string name, int y)
        {
            Label? l = Get(name) as Label;

            if (l == null || l.Parent == null)
                return;

            l.AutoSize = true;
            l.MaximumSize = Size.Empty;

            Size size = l.PreferredSize;
            l.Location = new Point(Math.Max(0, (l.Parent.ClientSize.Width - size.Width) / 2), Y(y));
        }

        public void LeftLabel(string name, int x, int y)
        {
            Label? l = Get(name) as Label;

            if (l == null)
                return;

            l.AutoSize = true;
            l.MaximumSize = Size.Empty;
            l.Location = new Point(X(x), Y(y));
        }

        // Right-aligned label that stays right-aligned when code changes
        // its text (e.g. "Welcome, <name>").
        public void RightLabel(string name, int right, int y)
        {
            Label? l = Get(name) as Label;

            if (l == null)
                return;

            int rightPx = X(right);
            int yPx = Y(y);

            Action place = () =>
            {
                l.AutoSize = true;
                l.MaximumSize = Size.Empty;
                l.Location = new Point(Math.Max(0, rightPx - l.PreferredSize.Width), yPx);
            };

            place();

            object marker;

            if (!Hooked.TryGetValue(l, out marker))
            {
                Hooked.Add(l, new object());
                l.TextChanged += (s, e) => place();
            }
        }

        public void FixedLabel(string name, int x, int y, int w, int h, ContentAlignment align)
        {
            Label? l = Get(name) as Label;

            if (l == null)
                return;

            l.AutoSize = false;
            l.Bounds = new Rectangle(X(x), Y(y), X(w), Y(h));
            l.TextAlign = align;
        }

        public void EnsureSubtitle(Control parent, string name, string text)
        {
            if (Get(name) != null)
                return;

            Label l = new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = FormStyleHelper.Fonts.Subtitle,
                ForeColor = FormStyleHelper.Theme.Text
            };

            parent.Controls.Add(l);
        }

        private Label EnsureFieldLabel(Control parent, string name, string text)
        {
            Label? existing = Get(name) as Label;

            if (existing != null)
                return existing;

            Label l = new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = FormStyleHelper.Fonts.Field,
                ForeColor = FormStyleHelper.Theme.Text
            };

            parent.Controls.Add(l);
            return l;
        }

        // Dashboard card: number on top, caption below, both centred and
        // kept centred when the count changes.
        public void CenterAllLabelsInCard(string cardName, int numberY, int captionY)
        {
            Control? card = Get(cardName);

            if (card == null)
                return;

            foreach (Control k in card.Controls)
            {
                Label? l = k as Label;

                if (l == null)
                    continue;

                bool isNumber = l.Name.EndsWith("Count", StringComparison.OrdinalIgnoreCase);
                int yPx = Y(isNumber ? numberY : captionY);

                Action place = () =>
                {
                    l.AutoSize = true;
                    l.MaximumSize = new Size(card.ClientSize.Width - X(8), 0);
                    l.Location = new Point(Math.Max(0, (card.ClientSize.Width - l.PreferredSize.Width) / 2), yPx);
                };

                place();

                object marker;

                if (!Hooked.TryGetValue(l, out marker))
                {
                    Hooked.Add(l, new object());
                    l.TextChanged += (s, e) => place();
                }
            }
        }

        // ---------------------------------------------------------------
        // Label + input rows
        // ---------------------------------------------------------------
        public int Rows(int inputX, int inputW, int y, int gap, params RowSpec[] rows)
        {
            return RowsCore(null, inputX, inputW, y, gap, rows);
        }

        public int RowsIn(string containerName, int inputX, int inputW, int y, int gap, params RowSpec[] rows)
        {
            Control? container = Get(containerName);

            if (container == null)
                return y;

            return RowsCore(container, inputX, inputW, y, gap, rows);
        }

        private int RowsCore(Control? container, int inputX, int inputW, int y, int gap, RowSpec[] rows)
        {
            int yPx = Y(y);
            int x = X(inputX);
            int w = X(inputW);
            int singleLine = FormStyleHelper.SingleLineHeight();

            foreach (RowSpec row in rows)
            {
                Control? input = container != null
                    ? container.Controls.Find(row.InputName, true).FirstOrDefault()
                    : Get(row.InputName);

                if (input == null || input.Parent == null)
                    continue;

                input.Dock = DockStyle.None;
                input.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                int h;
                Label? valueLabel = input as Label;

                if (valueLabel != null)
                {
                    // Displayed value: fixed width, wraps / ellipsis instead
                    // of running off the form.
                    valueLabel.AutoSize = false;
                    valueLabel.AutoEllipsis = true;
                    valueLabel.MaximumSize = Size.Empty;
                    h = row.Height > 0 ? Y(row.Height) : singleLine + Y(8);
                    valueLabel.TextAlign = row.Height > 0
                        ? ContentAlignment.TopLeft
                        : ContentAlignment.MiddleLeft;
                    input.Bounds = new Rectangle(x, yPx, w, h);
                }
                else if (row.Height > 0)
                {
                    TextBox? tb = input as TextBox;

                    if (tb != null && !tb.Multiline)
                        tb.Multiline = true;

                    input.Bounds = new Rectangle(x, yPx, w, Y(row.Height));
                    h = input.Height;
                }
                else
                {
                    // Single-line control: natural height from its font.
                    input.Location = new Point(x, yPx);
                    input.Width = w;
                    h = input.Height;
                }

                // Label
                Label? label = null;

                if (row.LabelText != null)
                    label = EnsureFieldLabel(input.Parent, row.LabelName ?? ("lblAuto_" + input.Name), row.LabelText);
                else if (row.LabelName != null)
                    label = Get(row.LabelName) as Label;

                if (label != null)
                {
                    label.AutoSize = true;
                    label.MaximumSize = Size.Empty;

                    Size ls = label.PreferredSize;
                    bool single = h <= singleLine * 2;

                    label.Location = new Point(
                        Math.Max(X(4), x - X(16) - ls.Width),
                        single ? yPx + (h - ls.Height) / 2 : yPx + Y(4));
                }

                // Optional icon button (password "eye") right of the input.
                Control? extra = Get(row.Extra);

                if (extra != null)
                {
                    extra.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    extra.Bounds = new Rectangle(x + w + X(6), yPx, h + X(10), h);
                }

                yPx += h + Y(gap);
            }

            return DesignY(yPx);
        }

        public void RadioRow(int inputX, int y, string labelName, string first, string second, int spacing)
        {
            Control? a = Get(first);
            Control? b = Get(second);
            Label? label = Get(labelName) as Label;

            int yPx = Y(y);
            int rowHeight = Math.Max(a != null ? a.PreferredSize.Height : 0, FormStyleHelper.SingleLineHeight());

            if (a != null)
            {
                a.Location = new Point(X(inputX), yPx + (rowHeight - a.PreferredSize.Height) / 2);
            }

            if (b != null)
            {
                b.Location = new Point(X(inputX + spacing), yPx + (rowHeight - b.PreferredSize.Height) / 2);
            }

            if (label != null)
            {
                label.AutoSize = true;
                Size ls = label.PreferredSize;
                label.Location = new Point(X(inputX) - X(16) - ls.Width, yPx + (rowHeight - ls.Height) / 2);
            }
        }

        // ---------------------------------------------------------------
        // Buttons
        // ---------------------------------------------------------------
        private int ButtonWidth(Control b)
        {
            int text = TextRenderer.MeasureText(b.Text, b.Font).Width + X(44);
            bool secondary = FormStyleHelper.IsSecondaryButton(b);
            return Math.Max(text, X(secondary ? 120 : 150));
        }

        public void ButtonRow(int y, params string[] names)
        {
            ButtonRowCore(y, 0, names);
        }

        public void ButtonRowUniform(int y, int width, params string[] names)
        {
            ButtonRowCore(y, width, names);
        }

        private void ButtonRowCore(int y, int uniformWidth, string[] names)
        {
            List<Control> buttons = names
                .Select(n => Get(n))
                .Where(b => b != null && Present(b!))
                .Select(b => b!)
                .ToList();

            if (buttons.Count == 0 || buttons[0].Parent == null)
                return;

            Control parent = buttons[0].Parent!;
            int gap = X(20);
            int height = Y(44);

            List<int> widths = buttons
                .Select(b => uniformWidth > 0 ? Math.Max(X(uniformWidth), ButtonWidth(b)) : ButtonWidth(b))
                .ToList();

            int total = widths.Sum() + gap * (buttons.Count - 1);
            int x = Math.Max(0, (parent.ClientSize.Width - total) / 2);

            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].Anchor = AnchorStyles.Top | AnchorStyles.Left;
                buttons[i].Bounds = new Rectangle(x, Y(y), widths[i], height);
                x += widths[i] + gap;
            }
        }

        public void ButtonAt(string name, int x, int y, int width)
        {
            Control? b = Get(name);

            if (b == null)
                return;

            int w = Math.Max(X(width), ButtonWidth(b));
            b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            b.Bounds = new Rectangle(X(x + width) - w, Y(y), w, Y(44));
        }

        public void SidebarButton(string name, int x, int y, int w, int h)
        {
            Button? b = Get(name) as Button;

            if (b == null)
                return;

            b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            b.Bounds = new Rectangle(X(x), Y(y), X(w), Y(h));
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(X(12), 0, 0, 0);
            b.AutoEllipsis = true;
        }

        // A row of mixed controls (label, input, buttons) centred on the page.
        public void Inline(int y, int rowHeight, params ItemSpec[] items)
        {
            List<KeyValuePair<Control?, int>> parts = new List<KeyValuePair<Control?, int>>();
            Control? parent = null;

            foreach (ItemSpec item in items)
            {
                if (item.Name == null)
                {
                    parts.Add(new KeyValuePair<Control?, int>(null, X(item.GapWidth)));
                    continue;
                }

                Control? c = Get(item.Name);

                if (c == null || !Present(c))
                    continue;

                parent = parent ?? c.Parent;

                int width;

                if (item.Width > 0)
                {
                    width = X(item.Width);
                }
                else if (c is Label)
                {
                    Label l = (Label)c;
                    l.AutoSize = true;
                    l.MaximumSize = Size.Empty;
                    width = l.PreferredSize.Width;
                }
                else if (c is ButtonBase)
                {
                    width = ButtonWidth(c);
                }
                else
                {
                    width = c.Width;
                }

                parts.Add(new KeyValuePair<Control?, int>(c, width));
            }

            if (parent == null)
                return;

            int total = parts.Sum(p => p.Value);
            int x = Math.Max(0, (parent.ClientSize.Width - total) / 2);
            int top = Y(y);
            int rowH = Y(rowHeight);

            foreach (KeyValuePair<Control?, int> part in parts)
            {
                Control? c = part.Key;

                if (c != null)
                {
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                    if (c is ButtonBase)
                    {
                        c.Bounds = new Rectangle(x, top, part.Value, rowH);
                    }
                    else if (c is Label)
                    {
                        Label l = (Label)c;
                        l.Location = new Point(x, top + (rowH - l.PreferredSize.Height) / 2);
                    }
                    else
                    {
                        c.Width = part.Value;
                        c.Location = new Point(x, top + (rowH - c.Height) / 2);
                    }
                }

                x += part.Value;
            }
        }

        // Shows a real Button in place of a TextBox that is used as a
        // button. Clicking it raises the TextBox's own Click event, so the
        // existing handler in the form's code runs unchanged.
        public void ProxyButton(string textBoxName, string proxyName)
        {
            Control? source = Get(textBoxName);

            if (source == null || source.Parent == null)
                return;

            if (Get(proxyName) != null)
                return;

            Button proxy = new Button
            {
                Name = proxyName,
                Text = source.Text.Trim()
            };

            proxy.Click += (s, e) => RaiseClick(source);

            source.Parent.Controls.Add(proxy);
            source.Visible = false;

            FormStyleHelper.StyleSingleButton(proxy);
        }

        private static void RaiseClick(Control target)
        {
            MethodInfo? onClick = typeof(Control).GetMethod(
                "OnClick",
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new[] { typeof(EventArgs) },
                null);

            if (onClick != null)
                onClick.Invoke(target, new object[] { EventArgs.Empty });
        }
    }
}
