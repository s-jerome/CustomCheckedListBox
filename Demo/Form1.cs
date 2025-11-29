using CustomCheckedListBoxFramework;

namespace Demo
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// The panels that needs to be invalidated when the form is resized.
        /// </summary>
        private List<Panel> _panelsToInvalidate = new List<Panel>();
        private List<Object> _items = new List<Object>();
        private Pen _pen = new Pen(new SolidBrush(Color.Black));

        public Form1()
        {
            InitializeComponent();

            ChangeSizesToDrawSeparatorLines();
            CenterToScreen();

            for (int i = 0; i < 8; i++)
            {
                _items.Add(new ItemModel("Blue", Color.Blue));
                _items.Add(new ItemModel("Green", Color.Green));
                _items.Add(new ItemModel("HotPink", Color.HotPink));
                _items.Add(new ItemModel("Orange", Color.Orange));
                _items.Add(new ItemModel("Red", Color.Red));
                _items.Add(new ItemModel("YellowGreen", Color.YellowGreen));
                _items.Add("Not a color");
            }

            ToggleItemColorProvider(customCheckedListBox1);
            FillCLB(checkedListBox1);
            FillCLB(customCheckedListBox1);

            checkBox_regular_CheckOnClick.CheckedChanged -= checkBox_regular_CheckOnClick_CheckedChanged;
            checkBox_regular_CheckOnClick.Checked = checkedListBox1.CheckOnClick;
            checkBox_regular_CheckOnClick.CheckedChanged += checkBox_regular_CheckOnClick_CheckedChanged;
            checkBox_custom_CheckOnClick.CheckedChanged -= checkBox_custom_CheckOnClick_CheckedChanged;
            checkBox_custom_CheckOnClick.Checked = customCheckedListBox1.CheckOnClick;
            checkBox_custom_CheckOnClick.CheckedChanged += checkBox_custom_CheckOnClick_CheckedChanged;
        }

        private void ChangeSizesToDrawSeparatorLines()
        {
            Int32 width = 0;
            Panel? lastPanel = null;
            for (int i = 0; i < this.Controls.Count; i++)
            {
                Panel? panel = this.Controls[i] as Panel;
                if (panel == null)
                    continue;
                if (lastPanel != null)
                {
                    lastPanel.Size = new Size(lastPanel.Size.Width + 1, lastPanel.Size.Height);
                    width++;
                    lastPanel.Paint += PaintPanelLine;
                    _panelsToInvalidate.Add(lastPanel);
                }
                lastPanel = panel;
                width += panel.Size.Width;
            }
            this.ClientSize = new Size(width, this.ClientSize.Height);
        }

        /// <summary>
        /// Add the items in the given CheckedListBox.
        /// </summary>
        /// <param name="clb"></param>
        private void FillCLB(CheckedListBox clb)
        {
            foreach (Object item in _items)
                clb.Items.Add(item);
        }

        private void ToggleItemColorProvider(CustomCheckedListBox customCLB)
        {
            if (customCLB.ItemColorProvider != null)
                customCLB.ItemColorProvider = null;
            else
                customCLB.ItemColorProvider = ItemColorProvider;
        }

        private Color? ItemColorProvider(Object item)
        {
            ItemModel? itemModel = item as ItemModel;
            if (itemModel != null)
                return itemModel.Color;
            else
                return null;
        }

        private void checkBox_regular_CheckOnClick_CheckedChanged(object? sender, EventArgs e)
        {
            checkedListBox1.CheckOnClick = checkBox_regular_CheckOnClick.Checked;
        }

        private void checkBox_custom_CheckOnClick_CheckedChanged(object? sender, EventArgs e)
        {
            customCheckedListBox1.CheckOnClick = checkBox_custom_CheckOnClick.Checked;
        }

        private void PaintPanelLine(object? sender, PaintEventArgs e)
        {
            if (sender == null || sender is not Panel)
                return;

            Panel panel = (Panel)sender;
            e.Graphics.DrawLine(_pen, 0, 25, 0, panel.ClientSize.Height - 25);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            //.. Invalidate the panels having a vertical drawn line.
            foreach (Panel panel in _panelsToInvalidate)
                panel.Invalidate();
        }

        private void button_switchParent_Click(object sender, EventArgs e)
        {
            if (customCheckedListBox1.Parent == panel_custom)
            {
                customCheckedListBox1.Parent = panel_regular;
                checkedListBox1.Parent = panel_custom;
            }
            else
            {
                customCheckedListBox1.Parent = panel_custom;
                checkedListBox1.Parent = panel_regular;
            }
        }
    }
}