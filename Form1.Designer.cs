#nullable enable
namespace Paint;

partial class Form1
{
    private System.ComponentModel.IContainer? components;
    private PictureBox canvasPictureBox = null!;
    private Panel canvasPanel = null!;
    private MenuStrip pageStrip = null!;
    private ToolStripDropDownButton shapesButton = null!;
    private readonly Dictionary<ToolType, Button> shapeButtons = new();
    private ToolStripMenuItem gridMenuItem = null!;
    private ColorSampleButton colorButton = null!;
    private ColorSampleButton secondaryColorButton = null!;
    private ColorSampleButton canvasColorToSecondaryButton = null!;
    private ComboBox outlineModeComboBox = null!;
    private ComboBox fillModeComboBox = null!;
    private NumericUpDown outlineWidthInput = null!;
    private NumericUpDown shapeOpacityInput = null!;
    private FlowLayoutPanel palettePanel = null!;
    private ToolStripButton undoButton = null!;
    private ToolStripButton redoButton = null!;
    private ToolStripMenuItem undoMenuItem = null!;
    private ToolStripMenuItem redoMenuItem = null!;
    private ToolStripButton eraseSelectionButton = null!;
    private ToolStripMenuItem eraseSelectionMenuItem = null!;
    private ToolStripButton cropButton = null!;
    private ToolStripMenuItem cropMenuItem = null!;
    private ToolStripMenuItem copyImageMenuItem = null!;
    private ToolStripMenuItem cutImageMenuItem = null!;
    private Label widthLabel = null!;
    private Label brushWidthCaption = null!;
    private NumericUpDown widthInput = null!;
    private TrackBar widthSlider = null!;
    private Label textFontSizeLabel = null!;
    private NumericUpDown textFontSizeInput = null!;
    private Label outlineWidthLabel = null!;
    private Label shapeOpacityLabel = null!;
    private FlowLayoutPanel brushOptionsPanel = null!;
    private FlowLayoutPanel shapeOptionsPanel = null!;
    private TableLayoutPanel textOptionsPanel = null!;
    private TextOptionsForm textOptionsWindow = null!;
    private ComboBox textFontComboBox = null!;
    private ComboBox textHorizontalComboBox = null!;
    private ComboBox textVerticalComboBox = null!;
    private ColorSampleButton textColorButton = null!;
    private ColorSampleButton textBackgroundButton = null!;
    private CheckBox textBoldButton = null!;
    private CheckBox textItalicButton = null!;
    private CheckBox textUnderlineButton = null!;
    private CheckBox textStrikeoutButton = null!;
    private readonly List<Image> toolbarImages = new();
    private ToolStripStatusLabel toolStatusLabel = null!;
    private ToolStripStatusLabel colorStatusLabel = null!;
    private ToolStripStatusLabel widthStatusLabel = null!;
    private ToolStripStatusLabel zoomStatusLabel = null!;
    private ToolStripStatusLabel coordinatesStatusLabel = null!;
    private ContextMenuStrip pageContextMenu = null!;
    private ContextMenuStrip canvasContextMenu = null!;
    private Font? documentTabFont;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Application.RemoveMessageFilter(this);
            isDrawing = false;
            FinishInlineText(false);
            drawingLassoPath?.Dispose();
            drawingLassoPath = null;
            movingBitmap?.Dispose();
            movingBitmap = null;
            pastedBitmap?.Dispose();
            pastedBitmap = null;
            pasteOriginalCanvasBitmap?.Dispose();
            pasteOriginalCanvasBitmap = null;
            canvasResizePreviewBitmap?.Dispose();
            canvasResizePreviewBitmap = null;
            if (canvasPictureBox != null) canvasPictureBox.Image = null;
            foreach (DrawingDocument document in documents) document.Dispose();
            documents.Clear();
            components?.Dispose();
            textOptionsWindow?.Dispose();
            textFonts.Dispose();
            documentTabFont?.Dispose();
            foreach (Image image in toolbarImages) image.Dispose();
            toolbarImages.Clear();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();
        Text = "MyPaint — графический редактор";
        ClientSize = new Size(1120, 820);
        MinimumSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        KeyPreview = true;
        Font = new Font("Segoe UI", 10F);
        BackColor = UiTheme.Background;
        ForeColor = UiTheme.Text;

        MenuStrip menu = new()
        {
            ShowItemToolTips = true, Renderer = new PageMenuRenderer(), Font = Font,
            BackColor = UiTheme.Surface, ForeColor = UiTheme.Text, Padding = new Padding(12, 6, 12, 6)
        };
        ToolStripMenuItem fileMenu = new("File");
        ToolStripMenuItem newMenuItem = new("New", null, New_Click) { ShortcutKeys = Keys.Control | Keys.N };
        ToolStripMenuItem openMenuItem = new("Open", null, Open_Click) { ShortcutKeys = Keys.Control | Keys.O };
        ToolStripMenuItem saveMenuItem = new("Save", null, Save_Click) { ShortcutKeys = Keys.Control | Keys.S };
        ToolStripMenuItem saveAsMenuItem = new("Save As", null, SaveAs_Click)
        {
            ShortcutKeys = Keys.Control | Keys.Shift | Keys.S
        };
        fileMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            newMenuItem, openMenuItem, saveMenuItem, saveAsMenuItem, new ToolStripSeparator(),
            new ToolStripMenuItem("Exit", null, (_, _) => Close())
        });
        ToolStripMenuItem editMenu = new("Edit") { Visible = false };
        undoMenuItem = new("Undo", null, Undo_Click) { ShortcutKeys = Keys.Control | Keys.Z };
        redoMenuItem = new("Redo", null, Redo_Click) { ShortcutKeys = Keys.Control | Keys.Y };
        eraseSelectionMenuItem = new("Erase Selection (Del)", null, EraseSelection_Click);
        editMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            undoMenuItem, redoMenuItem, new ToolStripSeparator(), eraseSelectionMenuItem
        });
        gridMenuItem = new ToolStripMenuItem("Пиксельная сетка (Ctrl+G)");
        gridMenuItem.Click += (_, _) => TogglePixelGrid();
        ToolStripMenuItem viewMenu = new("View");
        viewMenu.DropDownItems.Add(gridMenuItem);
        menu.Items.AddRange(new ToolStripItem[]
        {
            fileMenu, editMenu, CreateImageMenu(), viewMenu,
            new ToolStripMenuItem("Settings", null, Settings_Click)
        });
        foreach (ToolStripItem item in menu.Items) item.Padding = new Padding(12, 6, 12, 6);
        fileMenu.DropDown.Renderer = new PageMenuRenderer();
        fileMenu.DropDown.BackColor = UiTheme.Surface;
        MainMenuStrip = menu;
        pageStrip = new MenuStrip
        {
            Dock = DockStyle.Top, Renderer = new PageMenuRenderer(),
            BackColor = UiTheme.Background, ForeColor = UiTheme.Text,
            Font = Font, Padding = new Padding(12, 0, 12, 0), ShowItemToolTips = true,
            AutoSize = false, Height = 26
        };
        pageContextMenu = new ContextMenuStrip(components)
        {
            Renderer = new PageMenuRenderer(), BackColor = UiTheme.Surface, Font = Font
        };
        pageContextMenu.Items.Add("Delete", null, (_, _) =>
        {
            if (contextDocument != null) CloseDocument(contextDocument);
        });
        pageContextMenu.Items.Add("Copy", null, (_, _) =>
        {
            if (contextDocument != null) CopyDocument(contextDocument);
        });

        ToolStrip toolbar = new()
        {
            GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(12, 8, 12, 8),
            BackColor = UiTheme.Surface, Font = Font, Renderer = new PageMenuRenderer(),
            ImageScalingSize = new Size(24, 24)
        };
        Image shapesIcon = ToolIcons.Create("Rectangle");
        toolbarImages.Add(shapesIcon);
        shapesButton = new ToolStripDropDownButton("Фигуры", shapesIcon)
        {
            DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
            AutoSize = false, Size = new Size(120, 40), ToolTipText = "Выбрать фигуру", AutoToolTip = false
        };
        TableLayoutPanel shapesGrid = new()
        {
            ColumnCount = 4, RowCount = 3, Size = new Size(232, 166),
            BackColor = UiTheme.Surface, Padding = new Padding(6)
        };
        for (int i = 0; i < 4; i++) shapesGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (int i = 0; i < 3; i++) shapesGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 3));
        ToolTip shapeTips = new(components);
        ToolType[] availableShapes =
        {
            ToolType.Line, ToolType.Rectangle, ToolType.RoundedRectangle, ToolType.Ellipse,
            ToolType.Triangle, ToolType.RightTriangle, ToolType.Diamond, ToolType.Pentagon,
            ToolType.Hexagon, ToolType.Star, ToolType.RightArrow, ToolType.LeftArrow
        };
        for (int i = 0; i < availableShapes.Length; i++)
        {
            ToolType shape = availableShapes[i];
            Image icon = ToolIcons.Create(shape.ToString());
            toolbarImages.Add(icon);
            Button button = new()
            {
                Dock = DockStyle.Fill, Image = icon, FlatStyle = FlatStyle.Flat,
                Margin = new Padding(2), BackColor = UiTheme.Surface, Cursor = Cursors.Hand, TabStop = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = UiTheme.Hover;
            button.FlatAppearance.MouseDownBackColor = UiTheme.Pressed;
            shapeTips.SetToolTip(button, ShapeName(shape));
            button.Click += (_, _) => { shapesButton.HideDropDown(); SelectTool(shape); };
            shapesGrid.Controls.Add(button, i % 4, i / 4);
            shapeButtons.Add(shape, button);
        }
        shapesButton.DropDownItems.Add(new ToolStripControlHost(shapesGrid)
        {
            AutoSize = false, Size = shapesGrid.Size, Padding = Padding.Empty, Margin = Padding.Empty
        });
        if (shapesButton.DropDown is ToolStripDropDownMenu palette) palette.ShowImageMargin = false;
        foreach (ToolType tool in Enum.GetValues<ToolType>())
        {
            if (IsShapeTool(tool))
            {
                if (!toolbar.Items.Contains(shapesButton)) toolbar.Items.Add(shapesButton);
                continue;
            }
            string toolCaption = tool == ToolType.Mouse ? "Мышь" : tool == ToolType.Eyedropper ? "Пипетка"
                : tool == ToolType.Text ? "Plain Text"
                : tool == ToolType.Selection ? "Select Area" : tool == ToolType.Lasso ? "Lasso" : tool.ToString();
            ToolStripButton button = CreateToolbarButton(toolCaption, tool.ToString(), GetToolHotkey(tool).ToString());
            if (tool == ToolType.Mouse)
                button.ToolTipText = "Мышь — V\nПеретаскивайте холст левой кнопкой для перемещения вида";
            if (tool is ToolType.Rectangle or ToolType.Ellipse)
                button.ToolTipText += tool == ToolType.Rectangle ? "\nShift — квадрат" : "\nShift — круг";
            button.Click += (_, _) => SelectTool(tool);
            toolButtons.Add(tool, button);
            toolbar.Items.Add(button);
        }
        ToolStripDropDownButton brushesButton = new("Кисти", ToolIcons.Create("Pencil"))
        {
            DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
            AutoSize = false, Size = new Size(104, 40), ToolTipText = "Выбрать кисть", AutoToolTip = false
        };
        toolbarImages.Add(brushesButton.Image!);
        foreach (BrushStyle style in Enum.GetValues<BrushStyle>())
        {
            string captionText = style switch
            {
                BrushStyle.Round => "Обычная",
                BrushStyle.Calligraphy => "Каллиграфия",
                BrushStyle.Marker => "Маркер",
                BrushStyle.Airbrush => "Аэрограф",
                BrushStyle.Crayon => "Мелок",
                _ => style.ToString()
            };
            brushesButton.DropDownItems.Add(captionText, null, (_, _) =>
            {
                brushStyle = style;
                brushesButton.Text = captionText;
                SelectTool(ToolType.Pencil);
            });
        }
        toolbar.Items.Add(brushesButton);
        undoButton = CreateToolbarButton("Undo", "Undo", "Ctrl+Z");
        undoButton.Click += Undo_Click;
        redoButton = CreateToolbarButton("Redo", "Redo", "Ctrl+Y");
        redoButton.Click += Redo_Click;
        cropButton = CreateToolbarButton("Crop Selection", "Crop", "Обрезать по выделению");
        cropButton.Click += CropSelection_Click;
        eraseSelectionButton = CreateToolbarButton("Erase Selection", "Erase Selection", "Del");
        eraseSelectionButton.Click += EraseSelection_Click;
        ToolStripButton clearButton = CreateToolbarButton("Clear", "Clear", "Очистить холст");
        clearButton.Click += Clear_Click;
        toolbar.Items.AddRange(new ToolStripItem[]
        {
            new ToolStripSeparator(), clearButton,
            new ToolStripSeparator(), undoButton, redoButton, new ToolStripSeparator(), cropButton, eraseSelectionButton
        });

        FlowLayoutPanel widthPanel = new()
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(16, 8, 16, 8),
            BackColor = UiTheme.Background
        };
        brushWidthCaption = new() { Text = "Толщина:", AutoSize = true, ForeColor = UiTheme.Muted, Margin = new Padding(0, 9, 8, 0) };
        widthInput = new()
        {
            Minimum = 1, Maximum = 100, Value = brushWidth, Width = 65,
            BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(3, 6, 3, 0)
        };
        widthSlider = new ThemedTrackBar
        {
            Minimum = 1, Maximum = 100, Value = brushWidth, Width = 220,
            AutoSize = false, Height = 38, TickStyle = TickStyle.None, BackColor = UiTheme.Background,
            SmallChange = 1, LargeChange = 10, Margin = new Padding(8, 12, 0, 0)
        };
        widthLabel = new()
        {
            AutoSize = false, Size = new Size(60, 24), TextAlign = ContentAlignment.TopLeft,
            ForeColor = UiTheme.Muted, Margin = new Padding(10, 9, 0, 0)
        };
        widthInput.ValueChanged += (_, _) => SetBrushWidth((int)widthInput.Value);
        widthSlider.ValueChanged += (_, _) => SetBrushWidth(widthSlider.Value);
        colorButton = new ColorSampleButton
        {
            Text = "Color 1", Margin = new Padding(20, 0, 0, 0)
        };
        UiTheme.StyleButton(colorButton);
        colorButton.Click += Color_Click;
        secondaryColorButton = new ColorSampleButton
        {
            Text = "Color 2", Margin = new Padding(6, 0, 0, 0)
        };
        UiTheme.StyleButton(secondaryColorButton);
        secondaryColorButton.Click += Color_Click;
        canvasColorToSecondaryButton = new ColorSampleButton
        {
            Text = "↙ 2", SampleColor = settings.CanvasColor, Margin = new Padding(6, 0, 0, 0),
            AccessibleName = "Назначить цвет холста как Color 2"
        };
        UiTheme.StyleButton(canvasColorToSecondaryButton);
        canvasColorToSecondaryButton.Click += (_, _) => UseCanvasColorAsSecondary();
        outlineModeComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Width = 92, Margin = new Padding(12, 4, 0, 0)
        };
        outlineModeComboBox.Items.AddRange(new object[] { "Контур", "Без контура" });
        outlineModeComboBox.SelectedIndex = 0;
        outlineModeComboBox.SelectedIndexChanged += (_, _) => UpdateShapeOptions();
        fillModeComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Width = 92, Margin = new Padding(6, 4, 0, 0)
        };
        fillModeComboBox.Items.AddRange(new object[] { "Без заливки", "Заливка" });
        fillModeComboBox.SelectedIndex = 0;
        fillModeComboBox.SelectedIndexChanged += (_, _) => UpdateShapeOptions();
        outlineWidthInput = new NumericUpDown
        {
            Minimum = 1, Maximum = 100, Value = shapeOutlineWidth, Width = 58,
            Margin = new Padding(8, 6, 0, 0)
        };
        outlineWidthInput.ValueChanged += (_, _) =>
        {
            shapeOutlineWidth = (int)outlineWidthInput.Value;
            UpdatePendingShapeOptions();
        };
        shapeOpacityInput = new NumericUpDown
        {
            Minimum = 0, Maximum = 100, Value = shapeOpacity, Width = 58,
            Margin = new Padding(8, 6, 0, 0)
        };
        shapeOpacityInput.ValueChanged += (_, _) =>
        {
            shapeOpacity = (int)shapeOpacityInput.Value;
            UpdatePendingShapeOptions();
        };
        palettePanel = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(10, 0, 0, 0), Padding = new Padding(0, 4, 0, 0),
            WrapContents = false, BackColor = Color.Transparent
        };
        foreach (Color color in new[] { Color.Black, Color.White, Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange })
        {
            ColorPaletteButton colorButtonItem = new(color);
            colorButtonItem.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right) secondaryColor = colorButtonItem.PaletteColor;
                else currentColor = colorButtonItem.PaletteColor;
                UpdatePendingShapeOptions();
                UpdateStatus();
            };
            palettePanel.Controls.Add(colorButtonItem);
        }
        textFontSizeLabel = new()
        {
            Text = "Размер (px):", AutoSize = true, Margin = new Padding(8, 5, 8, 0)
        };
        textFontSizeInput = new()
        {
            Minimum = 8, Maximum = 100, Value = textFontSize, Width = 75
        };
        textFontSizeInput.ValueChanged += (_, _) =>
        {
            textFontSize = (int)textFontSizeInput.Value;
            UpdateInlineTextFont();
        };
        textOptionsPanel = new TableLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 8
        };
        textOptionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        textOptionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (int i = 0; i < 8; i++) textOptionsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        textFontComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190, DropDownWidth = 270 };
        textFontComboBox.SelectedIndexChanged += (_, _) =>
        {
            if (textFontComboBox.SelectedItem is not string name) return;
            textFontName = name;
            UpdateInlineTextFont();
        };
        RefreshFontChoices();
        textColorButton = CreateTextOptionButton("Цвет текста");
        textColorButton.Click += TextColor_Click;
        textBackgroundButton = CreateTextOptionButton("Фон текста");
        textBackgroundButton.Click += TextBackground_Click;
        FlowLayoutPanel textStylePanel = new() { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        textBoldButton = CreateTextStyleButton("B", FontStyle.Bold, "Жирный");
        textItalicButton = CreateTextStyleButton("I", FontStyle.Italic, "Курсив");
        textUnderlineButton = CreateTextStyleButton("U", FontStyle.Underline, "Подчёркнутый");
        textStrikeoutButton = CreateTextStyleButton("S", FontStyle.Strikeout, "Зачёркнутый");
        textStylePanel.Controls.AddRange(new Control[]
        {
            textBoldButton, textItalicButton, textUnderlineButton, textStrikeoutButton
        });
        textHorizontalComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        textHorizontalComboBox.Items.AddRange(new object[] { "Слева", "По центру", "Справа" });
        textHorizontalComboBox.SelectedIndex = 0;
        textHorizontalComboBox.SelectedIndexChanged += (_, _) =>
        {
            textHorizontalAlignment = (System.Drawing.StringAlignment)textHorizontalComboBox.SelectedIndex;
            UpdateInlineTextLayout();
        };
        textVerticalComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        textVerticalComboBox.Items.AddRange(new object[] { "Сверху", "По центру", "Снизу" });
        textVerticalComboBox.SelectedIndex = 0;
        textVerticalComboBox.SelectedIndexChanged += (_, _) =>
        {
            textVerticalAlignment = (System.Drawing.StringAlignment)textVerticalComboBox.SelectedIndex;
            UpdateInlineTextLayout();
        };
        textOptionsPanel.Controls.Add(new Label { Text = "Шрифт:", AutoSize = true, Margin = new Padding(3, 5, 8, 3) }, 0, 0);
        textOptionsPanel.Controls.Add(textFontComboBox, 1, 0);
        textOptionsPanel.Controls.Add(textFontSizeLabel, 0, 1);
        textOptionsPanel.Controls.Add(textFontSizeInput, 1, 1);
        textOptionsPanel.Controls.Add(new Label { Text = "Начертание:", AutoSize = true, Margin = new Padding(3, 9, 8, 3) }, 0, 2);
        textOptionsPanel.Controls.Add(textStylePanel, 1, 2);
        textColorButton.Dock = textBackgroundButton.Dock = DockStyle.Fill;
        textOptionsPanel.Controls.Add(textColorButton, 0, 3);
        textOptionsPanel.SetColumnSpan(textColorButton, 2);
        textOptionsPanel.Controls.Add(textBackgroundButton, 0, 4);
        textOptionsPanel.SetColumnSpan(textBackgroundButton, 2);
        textOptionsPanel.Controls.Add(new Label { Text = "По ширине:", AutoSize = true, Margin = new Padding(3, 5, 8, 3) }, 0, 5);
        textOptionsPanel.Controls.Add(textHorizontalComboBox, 1, 5);
        textOptionsPanel.Controls.Add(new Label { Text = "По высоте:", AutoSize = true, Margin = new Padding(3, 5, 8, 3) }, 0, 6);
        textOptionsPanel.Controls.Add(textVerticalComboBox, 1, 6);
        Label textHint = new()
        {
            Text = "Ctrl+Enter — применить текст\nEsc — отменить ввод", AutoSize = true, Margin = new Padding(3, 14, 3, 3)
        };
        textOptionsPanel.Controls.Add(textHint, 0, 7);
        textOptionsPanel.SetColumnSpan(textHint, 2);
        textOptionsWindow = new TextOptionsForm(textOptionsPanel, ProcessTextOptionsKey);
        outlineWidthLabel = new Label { Text = "Контур:", AutoSize = true, Margin = new Padding(8, 10, 0, 0) };
        shapeOpacityLabel = new Label { Text = "Непрозр.:", AutoSize = true, Margin = new Padding(8, 10, 0, 0) };
        brushOptionsPanel = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = Padding.Empty
        };
        brushOptionsPanel.Controls.AddRange(new Control[] { brushWidthCaption, widthInput, widthSlider, widthLabel });
        shapeOptionsPanel = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, Margin = Padding.Empty
        };
        shapeOptionsPanel.Controls.AddRange(new Control[]
        {
            outlineWidthLabel, outlineWidthInput, shapeOpacityLabel, shapeOpacityInput
        });
        widthPanel.Controls.AddRange(new Control[]
        {
            brushOptionsPanel, colorButton, secondaryColorButton,
            canvasColorToSecondaryButton, palettePanel, outlineModeComboBox, fillModeComboBox,
            shapeOptionsPanel
        });

        canvasPanel = new()
        {
            Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiTheme.Workspace
        };
        canvasPanel.Paint += CanvasPanel_Paint;
        canvasPanel.Scroll += (_, _) => canvasPanel.Invalidate();
        canvasPanel.MouseDown += Canvas_MouseDown;
        canvasPanel.MouseMove += Canvas_MouseMove;
        canvasPanel.MouseUp += Canvas_MouseUp;
        canvasPanel.MouseCaptureChanged += (_, _) =>
        {
            if (!canvasPanel.Capture) EndCanvasPan();
        };
        canvasPictureBox = new CanvasPictureBox
        {
            Location = Point.Empty, Size = new Size(1, 1), TabStop = false,
            BackColor = settings.CanvasColor, SizeMode = PictureBoxSizeMode.StretchImage
        };
        canvasContextMenu = CreateCanvasContextMenu();
        canvasPictureBox.ContextMenuStrip = canvasContextMenu;
        canvasPanel.ContextMenuStrip = canvasContextMenu;
        canvasPanel.Controls.Add(canvasPictureBox);
        canvasPictureBox.MouseDown += Canvas_MouseDown;
        canvasPictureBox.MouseMove += Canvas_MouseMove;
        canvasPictureBox.MouseUp += Canvas_MouseUp;
        canvasPictureBox.Paint += Canvas_Paint;
        canvasPictureBox.MouseCaptureChanged += (_, _) =>
        {
            if (!canvasPictureBox.Capture && !isPanning)
            {
                if (canvasResizeMode != CanvasResizeMode.None)
                {
                    CancelCanvasResize();
                    return;
                }
                if (pastedBitmap != null) isDraggingPaste = false;
                else if (isDrawing) FinishDrawing();
            }
        };
        canvasPictureBox.MouseLeave += (_, _) =>
        {
            coordinatesStatusLabel.Text = "X: —, Y: —";
            canvasPictureBox.Invalidate();
        };

        StatusStrip status = new()
        {
            BackColor = UiTheme.Surface, ForeColor = UiTheme.Muted, Font = Font,
            Renderer = new PageMenuRenderer(), SizingGrip = false, Padding = new Padding(12, 4, 12, 4)
        };
        toolStatusLabel = new() { BorderSides = ToolStripStatusLabelBorderSides.Right };
        colorStatusLabel = new() { BorderSides = ToolStripStatusLabelBorderSides.Right };
        widthStatusLabel = new() { BorderSides = ToolStripStatusLabelBorderSides.Right };
        zoomStatusLabel = new() { BorderSides = ToolStripStatusLabelBorderSides.Right };
        coordinatesStatusLabel = new("X: —, Y: —") { Spring = true, TextAlign = ContentAlignment.MiddleRight };
        status.Items.AddRange(new ToolStripItem[]
        {
            toolStatusLabel, colorStatusLabel, widthStatusLabel, zoomStatusLabel, coordinatesStatusLabel
        });

        Controls.Add(canvasPanel);
        Controls.Add(pageStrip);
        Controls.Add(widthPanel);
        Controls.Add(toolbar);
        Controls.Add(menu);
        Controls.Add(status);
        ResumeLayout(true);
    }

    private ToolStripButton CreateToolbarButton(string text, string iconName, string shortcut)
    {
        Image image = ToolIcons.Create(iconName);
        toolbarImages.Add(image);
        return new ToolStripButton(text, image)
        {
            DisplayStyle = ToolStripItemDisplayStyle.Image, AutoSize = false, Size = new Size(44, 40),
            Margin = new Padding(3, 0, 3, 0), AutoToolTip = false, ToolTipText = $"{text} — {shortcut}",
            AccessibleName = text, AccessibleDescription = shortcut
        };
    }

    private static ColorSampleButton CreateTextOptionButton(string text) => new()
    {
        Text = text, Margin = new Padding(3, 5, 3, 5)
    };

    private CheckBox CreateTextStyleButton(string text, FontStyle style, string toolTip)
    {
        CheckBox button = new()
        {
            Appearance = Appearance.Button, Text = text, AutoSize = false, Size = new Size(42, 34),
            TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 3, 5, 3),
            FlatStyle = FlatStyle.Flat, Tag = style, AccessibleName = toolTip
        };
        button.FlatAppearance.BorderColor = UiTheme.Border;
        button.CheckedChanged += (_, _) => UpdateTextStyle();
        return button;
    }
}

