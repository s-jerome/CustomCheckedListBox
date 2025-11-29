using System.ComponentModel;
using System.Windows.Forms.VisualStyles;

namespace CustomCheckedListBoxCore
{
    public class CustomCheckedListBox : CheckedListBox
    {
        private const Int32 BORDER_SIZE = 1;

        private Int32 _itemHeight;
        private Object[]? _items;
        private CheckState[]? _checkStates;

        private TextBox? _searchTextBox;
        /// <summary>
        /// Determine wether the TextBox is placed at the bottom of the CheckedListBox, or at the top.
        /// <br/>
        /// I think the bottom is better, because it will less mask the text of the items.
        /// </summary>
        private readonly Boolean _placeSearchTextBoxAtBottom = true;

        private Control? _previousParent;
        private Boolean _parentIsChangingWhileSearching = false;

        /// <summary>
        /// Used to set a custom color for the given item.
        /// <br/>
        /// To use the default color, return null (don't return Color.Empty).
        /// </summary>
        public Func<Object, Color?>? ItemColorProvider { get; set; }

        /// <summary>
        /// The background color used when an item is selected.
        /// </summary>
        private Color _selectionBackColor = Color.LightGray;

        /// <summary>
        /// The foreground color used when an item is selected.
        /// </summary>
        private Color _selectionForeColor = Color.DarkGoldenrod;

        /// <summary>
        /// Determines if the selection is made on the full item width, including the check box.
        /// </summary>
        private Boolean _selectFullItemWidth = true;

        /// <summary>
        /// Gets or sets the background color used when an item is selected.
        /// </summary>
        [Category("Appearance")]
        [DefaultValue(typeof(Color), "LightGray")]
        [Description("The background color used when an item is selected.")]
        public Color SelectionBackColor
        {
            get
            {
                return _selectionBackColor;
            }
            set
            {
                if (_selectionBackColor != value)
                {
                    _selectionBackColor = value;

                    InvalidateIfNeeded();
                }
            }
        }

        /// <summary>
        /// Gets or sets the foreground color used when an item is selected.
        /// </summary>
        [Category("Appearance")]
        [DefaultValue(typeof(Color), "DarkGoldenrod")]
        [Description("The foreground color used when an item is selected.")]
        public Color SelectionForeColor
        {
            get
            {
                return _selectionForeColor;
            }
            set
            {
                if (_selectionForeColor != value)
                {
                    _selectionForeColor = value;

                    InvalidateIfNeeded();
                }
            }
        }

        /// <summary>
        /// Determines if the selection is made on the full item width, including the check box.
        /// </summary>
        [Category("Appearance")]
        [DefaultValue(true)]
        [Description("Determines if the selection is made on the full item width, including the check box.")]
        public Boolean SelectFullItemWidth
        {
            get
            {
                return _selectFullItemWidth;
            }
            set
            {
                if (_selectFullItemWidth != value)
                {
                    _selectFullItemWidth = value;

                    InvalidateIfNeeded();
                }
            }
        }

        private void InvalidateIfNeeded()
        {
            // see if we have some items, and only invalidate if we do.
            ObjectCollection items = (ObjectCollection)Items;
            if ((items is not null) && (items.Count > 0))
            {
                Invalidate();
            }
        }

        private struct ItemColor
        {
            /// <summary>
            /// Determine if there is a custom color for the item.
            /// </summary>
            public Boolean HasValue;
            /// <summary>
            /// The color to use for the item.
            /// </summary>
            public Color CustomColor;

            public ItemColor(Boolean hasValue, Color color)
            {
                this.HasValue = hasValue;
                this.CustomColor = color;
            }
        }

        private ItemColor GetItemColor(Object item)
        {
            if (ItemColorProvider != null)
            {
                Color? color = ItemColorProvider(item);
                //.. I think checking "!= null" and "HasValue" is the same thing, but just to be sure I do both.
                if (color != null && color.HasValue)
                    return new ItemColor(true, color.Value);
            }
            return new ItemColor(false, Color.Empty);
        }

        protected override void OnItemCheck(ItemCheckEventArgs ice)
        {
            base.OnItemCheck(ice);

            if (_items == null || _checkStates == null || this.Items.Count == 0)
            {
                //.. Items are checked before the first search was made.
                return;
            }

            Object itemChecked = this.Items[ice.Index];
            for (int i = 0; i < _items.Length; i++)
            {
                Object item = _items[i];
                if (item == itemChecked)
                {
                    _checkStates[i] = ice.NewValue;
                    break;
                }
            }
        }

        /// <summary>
        /// Handle the parent changed event, especially if we are searching while it happens.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            //.. If the current CustomCheckedListBox has its parent changed,
            //.. this event will be fired 2 times : first when it's removed from its previous parent,
            //.. and then when it's added to its new parent.

            if (_previousParent != null && this.Parent == null && _searchTextBox != null)
            {
                //.. We get here when the current CustomCheckedListBox is removed from its parent while we are searching.
                _parentIsChangingWhileSearching = true;
                _previousParent.Controls.Remove(_searchTextBox);
            }
            else if (_parentIsChangingWhileSearching)
            {
                //.. We get here when the current CustomCheckedListBox is added to its new parent.
                PlaceTextBox();
                _parentIsChangingWhileSearching = false;
            }
            _previousParent = this.Parent;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            //.. This function is used to:
            //.. - display a TextBox when pressing Ctrl+F to search items
            //.. - remove the TextBox when pressing Escape

            if (keyData.HasFlag(Keys.Control) && keyData.HasFlag(Keys.F))
            {
                if (_searchTextBox != null)
                {
                    if (_searchTextBox.Focused == false)
                        _searchTextBox.Focus();
                    return true;
                }

                if (_items == null)
                {
                    //.. It's the first time a search is made, so every items are present.
                    //.. Their state is saved to be restored when needed.
                    Int32 numberItems = this.Items.Count;
                    _items = new Object[numberItems];
                    _checkStates = new CheckState[numberItems];
                    for (int i = 0; i < numberItems; i++)
                    {
                        _items[i] = this.Items[i];
                        CheckState state = this.GetItemCheckState(i);
                        _checkStates[i] = state;
                    }
                }

                AddTextBox();
            }
            else if (keyData.HasFlag(Keys.Escape) && _searchTextBox != null)
            {
                RemoveTextBox(this.Parent);
                this.Focus();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Add the TextBox in the parent.
        /// <br/>
        /// I choose to add the TextBox in the parent instead of having to create a UserControl.
        /// </summary>
        private void AddTextBox()
        {
            if (this.Parent == null)
                return;

            _searchTextBox = new TextBox();
            _searchTextBox.TextChanged += TextBox_TextChanged;
            _searchTextBox.KeyDown += TextBox_KeyDown;
            PlaceTextBox();
        }

        private void PlaceTextBox()
        {
            if (_searchTextBox == null)
                return;

            //.. Adding the TextBox to the parent before setting its location allows it to inherit the size of the font
            //.. that will impact its height.
            this.Parent.Controls.Add(_searchTextBox);

            Int32 locationX = GetTextBoxLocationX();
            if (_placeSearchTextBoxAtBottom)
            {
                _searchTextBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                _searchTextBox.Location = new Point(locationX, this.Location.Y + this.ClientSize.Height - _searchTextBox.Height);
            }
            else
            {
                _searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                _searchTextBox.Location = new Point(locationX, _searchTextBox.Margin.Top);
            }

            //.. To place the TextBox in front of the CheckedListBox.
            Int32 childIndex = this.Parent.Controls.GetChildIndex(this);
            this.Parent.Controls.SetChildIndex(_searchTextBox, childIndex - 1);
            _searchTextBox.Focus();
        }

        private void RemoveTextBox(Control? parent)
        {
            if (parent == null || _searchTextBox == null)
                return;
            Boolean textIsNotEmpty = _searchTextBox.Text != "";
            parent.Controls.Remove(_searchTextBox);
            _searchTextBox.Dispose();
            _searchTextBox = null;
            if (textIsNotEmpty)
            {
                //.. If the text was empty, all the items are already in the CheckedListBox, so no need to filter to restore them.
                Filter();
            }
        }

        private void TextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                RemoveTextBox(this.Parent);
                this.Focus();
            }
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            if (_items == null || _checkStates == null)
                return;

            String? searchToLower = _searchTextBox?.Text.ToLower();

            this.SuspendLayout();
            this.Items.Clear();
            for (int i = 0; i < _items.Length; i++)
            {
                Object item = _items[i];
                String text = this.GetItemText(item);
                if (searchToLower != null)
                {
                    String textToLower = text.ToLower();
                    if (textToLower.Contains(searchToLower) == false)
                        continue;
                }
                this.Items.Add(item, _checkStates[i]);
            }
            this.ResumeLayout();

            if (CheckOnClick == false)
            {
                //.. To check an item, we need to click twice on it.
                //.. Let's say I click one time on the first item, it's not checked.
                //.. Then I Ctrl+F, write something, the list is filtered.
                //.. Now I click one time on the first item, that is not the same as before the search,
                //.. that item will be checked on the first click, because the private variable "_lastSelected"
                //.. of the CheckedListBox was not reset, it will have the value 0, so when I made my single click
                //.. it will understand that's the second click and check the item.
                //.. Since it's a private variable, to reset it, the function "OnSelectedIndexChanged" has to be called.

                if (SelectedIndex >= 0)
                {
                    //.. The value should have been set to -1 when the list of items was cleared.
                    //.. But I check anyway because it's important that the value is -1 because
                    //.. that value will be given to "_lastSelected", and that will reset it.
                    SelectedIndex = -1;
                }
                //.. By calling this function, "_lastSelected" will be reset to -1
                this.OnSelectedIndexChanged(new EventArgs());
            }

            if (_searchTextBox != null && (_searchTextBox.Anchor & AnchorStyles.Right) == AnchorStyles.Right)
            {
                //.. Move the x axis of the TextBox depending on if the vertical scrollbar is visible or not.
                //.. The width of the ClientSize changes whether it's visible or not, that's cool.
                Int32 locationX = GetTextBoxLocationX();
                if (_searchTextBox.Location.X != locationX)
                    _searchTextBox.Location = new Point(locationX, _searchTextBox.Location.Y);
            }
        }

        private Int32 GetTextBoxLocationX()
        {
            //.. It's better to use ClientSize instead of Size because it includes the vertical scrollbar width if it's visible.
            return this.Location.X + this.ClientSize.Width - _searchTextBox!.Width;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            //.. I deliberately leave the most of the source code as possible (with the comments etc.)
            //.. and added my modifications.

#if true
            if (Font.Height < 0)
            {
                Font = Control.DefaultFont;
            }

            if (e.Index >= 0)
            {
                Object item;
                if (e.Index < Items.Count)
                {
                    item = Items[e.Index];
                }
                else
                {
                    // If the item is not part of our collection, we will just get the string for it and display it.

                    //item = NativeGetItemText(e.Index);
                    //.. I had to create an alternative to NativeGetItemText:
                    item = GetItemTextHelper.GetItemText(Handle, e.Index);
                }

                Rectangle bounds = e.Bounds;
                //int height = ItemHeight;
                Int32 height = e.Bounds.Height;

                // Set up the appearance of the checkbox

                ButtonState state = ButtonState.Normal;
                //if (_flat)
                if (ThreeDCheckBoxes == false)
                {
                    state |= ButtonState.Flat;
                }
                if (e.Index < Items.Count)
                {
                    //switch (CheckedItems.GetCheckedState(e.Index))
                    //.. GetItemCheckState calls CheckedItems.GetCheckedState.
                    CheckState checkState = GetItemCheckState(e.Index);
                    switch (checkState)
                    {
                        case CheckState.Checked:
                            state |= ButtonState.Checked;
                            break;
                        case CheckState.Indeterminate:
                            state |= ButtonState.Checked | ButtonState.Inactive;
                            break;
                    }
                }

                CheckBoxState cbState;
                Int32 idealCheckSize;
                // If we are drawing themed CheckBox get the size from the renderer which can change with DPI.
                if (Application.RenderWithVisualStyles)
                {
                    //VisualStyles.CheckBoxState cbState = CheckBoxRenderer.ConvertFromButtonState(
                    //    state,
                    //    isMixed: false,
                    //    (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                    cbState = ConvertFromButtonState(state, false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                    //.. Height and Width should have the same value.
                    idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, cbState).Width;
                }
                else
                {
                    cbState = CheckBoxState.UncheckedNormal;
                    idealCheckSize = 13;
                }

                // Determine bounds for the checkbox
                Int32 centeringFactor = Math.Max((height - idealCheckSize) / 2, 0);
                // Keep the checkbox within the item's upper and lower bounds
                if (centeringFactor + idealCheckSize > bounds.Height)
                {
                    centeringFactor = bounds.Height - idealCheckSize;
                }

                Int32 scaledListItemStartPosition = 1;
                Rectangle box = new Rectangle(
                    bounds.X + scaledListItemStartPosition,
                    bounds.Y + centeringFactor,
                    idealCheckSize,
                    idealCheckSize);
                if (RightToLeft == RightToLeft.Yes)
                {
                    // For a RightToLeft checked list box, we want the checkbox
                    // to be drawn at the right.
                    // So we override the X position.
                    box.X = bounds.X + bounds.Width - idealCheckSize - scaledListItemStartPosition;
                }

                //.. The checkbox is drawn later.
                //if (Application.RenderWithVisualStyles)
                //{
                //    VisualStyles.CheckBoxState cbState = CheckBoxRenderer.ConvertFromButtonState(
                //        state,
                //        isMixed: false,
                //        ((e.State & DrawItemState.HotLight) == DrawItemState.HotLight));

                //    CheckBoxRenderer.DrawCheckBoxWithVisualStyles(e, new Point(box.X, box.Y), cbState, HandleInternal);
                //}
                //else
                //{
                //    ControlPaint.DrawCheckBox(e.Graphics, box, state);
                //}

                // Determine bounds for the text portion of the item
                Int32 textX = idealCheckSize + (scaledListItemStartPosition * 2);
                Rectangle textBounds = new Rectangle(
                    bounds.X + textX,
                    bounds.Y,
                    bounds.Width - textX,
                    bounds.Height);

                if (RightToLeft == RightToLeft.Yes)
                {
                    // For a RightToLeft checked list box, we want the text
                    // to be drawn at the left.
                    // So we override the X position.
                    textBounds.X = bounds.X;
                }

                String text = GetItemText(item);
                Color backColor = (SelectionMode != SelectionMode.None) ? e.BackColor : BackColor;
                Color foreColor;
                ItemColor itemColor = GetItemColor(item);
                if (itemColor.HasValue)
                {
                    foreColor = itemColor.CustomColor;
                }
                else
                {
                    if (Enabled)
                        foreColor = (SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor;
                    else
                        foreColor = SystemColors.GrayText;
                }
                if (SelectionMode != SelectionMode.None && (e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    if (Enabled)
                    {
                        backColor = _selectionBackColor;
                        if (itemColor.HasValue == false)
                            foreColor = _selectionForeColor;
                    }
                    else
                    {
                        backColor = SystemColors.InactiveBorder;
                        foreColor = SystemColors.GrayText;
                    }
                }

                // Draw the text

                // Due to some sort of unpredictable painting optimization in the Windows ListBox control,
                // we need to always paint the background rectangle for the current line.

                Rectangle selectBounds = _selectFullItemWidth ? bounds : textBounds;
                //if (!backColor.HasTransparency())
                if (HasTransparency(backColor) == false)
                {
                    //using var hdc = new DeviceContextHdcScope(e);
                    //using var hbrush = new Gdi32.CreateBrushScope(backColor);
                    //hdc.FillRectangle(textBounds, hbrush);
                    DrawBackgroundWithoutTransparencyHelper.DrawBackground(e.Graphics, backColor, selectBounds);
                }
                else
                {
                    // Need to use GDI+
                    //.. By default, transparent backcolor is not supported, so we should never get here.
                    //.. See the source code for the BackColor property, an exception is thrown if a color with transparency is set.
                    //.. To support it, this needs to be set :
                    //.. SetStyle(ControlStyles.SupportsTransparentBackColor, true);
                    using SolidBrush brush = new SolidBrush(backColor);
                    e.Graphics.FillRectangle(brush, selectBounds);
                }

                // Draw the checkbox.
                //.. It's important to draw it after drawing the background, in case of the selection is made on the full item width,
                //.. otherwise the checkbox won't be visible because the background will be drawn on top of it.
                if (Application.RenderWithVisualStyles)
                {
                    //.. Source code:
                    //VisualStyles.CheckBoxState cbState = CheckBoxRenderer.ConvertFromButtonState(
                    //    state,
                    //    isMixed: false,
                    //    ((e.State & DrawItemState.HotLight) == DrawItemState.HotLight));
                    //CheckBoxRenderer.DrawCheckBoxWithVisualStyles(e, new Point(box.X, box.Y), cbState, HandleInternal);

                    //.. The function DrawCheckBox calls the function DrawCheckBoxWithVisualStyles
                    //.. with minor differences (the Handle is not passed).
                    //.. The alternative would be to recreate the function CheckBoxRenderer.DrawCheckBoxWithVisualStyles
                    //.. by almost copying/pasting the entire code of VisualStyleRender having a lot of internal/private static stuff.
                    CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(box.X, box.Y), cbState);
                }
                else
                {
                    ControlPaint.DrawCheckBox(e.Graphics, box, state);
                }

                Rectangle stringBounds = new Rectangle(
                    textBounds.X + BORDER_SIZE,
                    textBounds.Y,
                    textBounds.Width - BORDER_SIZE,
                    textBounds.Height - 2 * BORDER_SIZE); // minus borders
                Font font = Font.Height > 0 ? Font : Control.DefaultFont;
                if (UseCompatibleTextRendering)
                {
                    using StringFormat format = new StringFormat();
                    if (UseTabStops)
                    {
                        //  Set tab stops so it looks similar to a ListBox, at least with the default font size.
                        Single tabDistance = 3.6f * Font.Height; // about 7 characters
                        Single[] tabStops = new Single[15];
                        Single tabOffset = -textX;
                        for (int i = 1; i < tabStops.Length; i++)
                        {
                            tabStops[i] = tabDistance;
                        }

                        //(
                        if (Math.Abs(tabOffset) < tabDistance)
                        {
                            tabStops[0] = tabDistance + tabOffset;
                        }
                        else
                        {
                            tabStops[0] = tabDistance;
                        }

                        format.SetTabStops(0, tabStops);
                    }
                    else if (UseCustomTabOffsets)
                    {
                        //Set TabStops to userDefined values
                        Int32 wpar = CustomTabOffsets.Count;
                        Single[] tabStops = new Single[wpar];
                        CustomTabOffsets.CopyTo(tabStops, 0);
                        format.SetTabStops(0, tabStops);
                    }

                    // Adjust string format for Rtl controls
                    if (RightToLeft == RightToLeft.Yes)
                    {
                        format.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
                    }

                    // ListBox doesn't word-wrap its items, so neither should CheckedListBox
                    //
                    format.FormatFlags |= StringFormatFlags.NoWrap;

                    // Set Trimming to None to prevent DrawString() from whacking the entire
                    // string when there is only one character per tab included in the string.
                    format.Trimming = StringTrimming.None;

                    // Do actual drawing
                    //using var brush = foreColor.GetCachedSolidBrushScope();
                    SolidBrush brush = CachedSolidBrushHelper.GetSolidBrush(foreColor);
                    e.Graphics.DrawString(text, font, brush, stringBounds, format);
                }
                else
                {
                    TextFormatFlags flags = TextFormatFlags.Default;
                    flags |= TextFormatFlags.NoPrefix;

                    if (UseTabStops || UseCustomTabOffsets)
                    {
                        flags |= TextFormatFlags.ExpandTabs;
                    }

                    // Adjust string format for Rtl controls
                    if (RightToLeft == RightToLeft.Yes)
                    {
                        flags |= TextFormatFlags.RightToLeft;
                        flags |= TextFormatFlags.Right;
                    }

                    // Do actual drawing
                    TextRenderer.DrawText(e, text, font, stringBounds, foreColor, flags);
                }

                // Draw the focus rect if required

                if ((e.State & DrawItemState.Focus) == DrawItemState.Focus &&
                    (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
                {
                    //ControlPaint.DrawBlackWhiteFocusRectangle(e.Graphics, textBounds, backColor);
                    ControlPaint.DrawFocusRectangle(e.Graphics, selectBounds, foreColor, backColor);
                }
            }

            if (Items.Count == 0 &&
                e.Bounds.Width > 2 * BORDER_SIZE && e.Bounds.Height > 2 * BORDER_SIZE)
            {
                Color backColor = (SelectionMode != SelectionMode.None) ? e.BackColor : BackColor;
                Rectangle bounds = e.Bounds;
                Rectangle emptyRectangle = new Rectangle(
                    bounds.X + BORDER_SIZE,
                    bounds.Y,
                    bounds.Width - BORDER_SIZE,
                    bounds.Height - 2 * BORDER_SIZE); // Upper and lower borders.

                if (Focused)
                {
                    // Draw focus rectangle for virtual first item in the list if there are no items in the list.
                    Color foreColor = (SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor;
                    if (!Enabled)
                    {
                        foreColor = SystemColors.GrayText;
                    }

                    ControlPaint.DrawFocusRectangle(e.Graphics, emptyRectangle, foreColor, backColor);
                }
                else if (!Application.RenderWithVisualStyles)
                {
                    // If VisualStyles are off, rectangle needs to be explicitly erased, when focus is lost.
                    // This is because of persisting empty focus rectangle when VisualStyles are off.
                    //using var brush = backColor.GetCachedSolidBrushScope();
                    SolidBrush brush = CachedSolidBrushHelper.GetSolidBrush(backColor);
                    e.Graphics.FillRectangle(brush, emptyRectangle);
                }
            }
#else
            //.. An light alternative of having to recode the entire "OnDrawItem" function
            //.. is to create a new DrawItemEventArgs and pass it to the original function.

            if (e.Index < 0 || this.Items.Count == 0)
            {
                base.OnDrawItem(e);
                return;
            }

            Object item = this.Items[e.Index];
            ItemColor itemColor = GetItemColor(item);
            if (itemColor.HasValue == false)
            {
                base.OnDrawItem(e);
                return;
            }

            DrawItemEventArgs e2 = new DrawItemEventArgs(e.Graphics, e.Font, e.Bounds, e.Index, e.State, itemColor.CustomColor, e.BackColor);
            IntPtr hdc1 = e.Graphics.GetHdc();
            e.Graphics.ReleaseHdc(hdc1);
            //IntPtr hdc2 = TransparencyPInvoke.GetDC(Handle);
            base.OnDrawItem(e2);
            return;
#endif
        }

        /// <summary>
        /// Copy/paste from .NET Core source code.
        /// </summary>
        /// <param name="state"></param>
        /// <param name="isMixed"></param>
        /// <param name="isHot"></param>
        /// <returns></returns>
        private static CheckBoxState ConvertFromButtonState(ButtonState state, bool isMixed, bool isHot)
        {
            if (isMixed)
            {
                if ((state & ButtonState.Pushed) == ButtonState.Pushed)
                {
                    return CheckBoxState.MixedPressed;
                }
                else if ((state & ButtonState.Inactive) == ButtonState.Inactive)
                {
                    return CheckBoxState.MixedDisabled;
                }
                else if (isHot)
                {
                    return CheckBoxState.MixedHot;
                }

                return CheckBoxState.MixedNormal;
            }
            else if ((state & ButtonState.Checked) == ButtonState.Checked)
            {
                if ((state & ButtonState.Pushed) == ButtonState.Pushed)
                {
                    return CheckBoxState.CheckedPressed;
                }
                else if ((state & ButtonState.Inactive) == ButtonState.Inactive)
                {
                    return CheckBoxState.CheckedDisabled;
                }
                else if (isHot)
                {
                    return CheckBoxState.CheckedHot;
                }

                return CheckBoxState.CheckedNormal;
            }
            else
            { //unchecked
                if ((state & ButtonState.Pushed) == ButtonState.Pushed)
                {
                    return CheckBoxState.UncheckedPressed;
                }
                else if ((state & ButtonState.Inactive) == ButtonState.Inactive)
                {
                    return CheckBoxState.UncheckedDisabled;
                }
                else if (isHot)
                {
                    return CheckBoxState.UncheckedHot;
                }

                return CheckBoxState.UncheckedNormal;
            }
        }

        /// <summary>
        ///  Returns true if the color has any transparency. If false, the color is fully opaque.
        /// </summary>
        private static Boolean HasTransparency(Color color)
        {
            return color.A != Byte.MaxValue;
        }

#if false
        //.. Original "OnDrawItem" function from the .NET Core source code

        /// <summary>
        ///  Actually goes and fires the drawItem event.  Inheriting controls
        ///  should use this to know when the event is fired [this is preferable to
        ///  adding an event handler yourself for this event].  They should,
        ///  however, remember to call base.OnDrawItem(e); to ensure the event is
        ///  still fired to external listeners
        /// </summary>
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            object item;

            if (Font.Height < 0)
            {
                Font = Control.DefaultFont;
            }

            if (e.Index >= 0)
            {
                if (e.Index < Items.Count)
                {
                    item = Items[e.Index];
                }
                else
                {
                    // If the item is not part of our collection, we will just get the string for it and display it.

                    item = NativeGetItemText(e.Index);
                }

                Rectangle bounds = e.Bounds;
                int height = ItemHeight; //.. 24

                // Set up the appearance of the checkbox

                ButtonState state = ButtonState.Normal;
                if (_flat) //.. false
                {
                    state |= ButtonState.Flat;
                }

                if (e.Index < Items.Count)
                {
                    switch (CheckedItems.GetCheckedState(e.Index))
                    {
                        case CheckState.Checked:
                            state |= ButtonState.Checked;
                            break;
                        case CheckState.Indeterminate:
                            state |= ButtonState.Checked | ButtonState.Inactive;
                            break;
                    }
                }

                // If we are drawing themed CheckBox get the size from the renderer which can change with DPI.
                if (Application.RenderWithVisualStyles) //.. true
                {
                    VisualStyles.CheckBoxState cbState = CheckBoxRenderer.ConvertFromButtonState(
                        state,
                        isMixed: false,
                        (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);

                    _idealCheckSize = CheckBoxRenderer.GetGlyphSize(e, cbState, HandleInternal).Width; //.. 13
                }

                // Determine bounds for the checkbox
                int centeringFactor = Math.Max((height - _idealCheckSize) / 2, 0); //.. 5 (height=24 / _idealCheckSize=13)

                // Keep the checkbox within the item's upper and lower bounds
                if (centeringFactor + _idealCheckSize > bounds.Height) //.. false
                {
                    centeringFactor = bounds.Height - _idealCheckSize;
                }

                //.. "{X=1,Y=5,Width=13,Height=13}"
                //.. "{X=1,Y=29,Width=13,Height=13}"
                Rectangle box = new Rectangle(
                    bounds.X + scaledListItemStartPosition,
                    bounds.Y + centeringFactor,
                    _idealCheckSize,
                    _idealCheckSize);

                if (RightToLeft == RightToLeft.Yes) //.. false
                {
                    // For a RightToLeft checked list box, we want the checkbox
                    // to be drawn at the right.
                    // So we override the X position.
                    box.X = bounds.X + bounds.Width - _idealCheckSize - scaledListItemStartPosition;
                }

                // Draw the checkbox.

                if (Application.RenderWithVisualStyles) //.. true
                {
                    VisualStyles.CheckBoxState cbState = CheckBoxRenderer.ConvertFromButtonState(
                        state,
                        isMixed: false,
                        ((e.State & DrawItemState.HotLight) == DrawItemState.HotLight));

                    CheckBoxRenderer.DrawCheckBoxWithVisualStyles(e, new Point(box.X, box.Y), cbState, HandleInternal);
                }
                else
                {
                    ControlPaint.DrawCheckBox(e.Graphics, box, state);
                }

                // Determine bounds for the text portion of the item
                //.. "{X=15,Y=0,Width=134,Height=24}"
                //.. "{X=15,Y=24,Width=134,Height=24}"
                Rectangle textBounds = new Rectangle(
                    bounds.X + _idealCheckSize + (scaledListItemStartPosition * 2),
                    bounds.Y,
                    bounds.Width - (_idealCheckSize + (scaledListItemStartPosition * 2)),
                    bounds.Height);

                if (RightToLeft == RightToLeft.Yes)
                {
                    // For a RightToLeft checked list box, we want the text
                    // to be drawn at the left.
                    // So we override the X position.
                    textBounds.X = bounds.X;
                }

                Color backColor = (SelectionMode != SelectionMode.None) ? e.BackColor : BackColor;
                Color foreColor = (SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor;
                if (!Enabled)
                {
                    foreColor = SystemColors.GrayText;
                }

                Font font = Font;

                // Setup text font, color, and text

                string text = GetItemText(item);

                if (SelectionMode != SelectionMode.None && (e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    if (Enabled)
                    {
                        backColor = SystemColors.Highlight;
                        foreColor = SystemColors.HighlightText;
                    }
                    else
                    {
                        backColor = SystemColors.InactiveBorder;
                        foreColor = SystemColors.GrayText;
                    }
                }

                // Draw the text

                // Due to some sort of unpredictable painting optimization in the Windows ListBox control,
                // we need to always paint the background rectangle for the current line.

                if (!backColor.HasTransparency()) //.. true
                {
                    using var hdc = new DeviceContextHdcScope(e);
                    using var hbrush = new Gdi32.CreateBrushScope(backColor);
                    hdc.FillRectangle(textBounds, hbrush);
                }
                else
                {
                    // Need to use GDI+
                    using var brush = backColor.GetCachedSolidBrushScope();
                    e.GraphicsInternal.FillRectangle(brush, textBounds);
                }

                //.. "{X=16,Y=0,Width=133,Height=22}"
                //.. "{X=16,Y=24,Width=133,Height=22}"
                Rectangle stringBounds = new Rectangle(
                    textBounds.X + BORDER_SIZE,
                    textBounds.Y,
                    textBounds.Width - BORDER_SIZE,
                    textBounds.Height - 2 * BORDER_SIZE); // minus borders

                if (UseCompatibleTextRendering) //.. false
                {
                    using StringFormat format = new StringFormat();
                    if (UseTabStops)
                    {
                        //  Set tab stops so it looks similar to a ListBox, at least with the default font size.
                        float tabDistance = 3.6f * Font.Height; // about 7 characters
                        float[] tabStops = new float[15];
                        float tabOffset = -(_idealCheckSize + (scaledListItemStartPosition * 2));
                        for (int i = 1; i < tabStops.Length; i++)
                        {
                            tabStops[i] = tabDistance;
                        }

                        //(
                        if (Math.Abs(tabOffset) < tabDistance)
                        {
                            tabStops[0] = tabDistance + tabOffset;
                        }
                        else
                        {
                            tabStops[0] = tabDistance;
                        }

                        format.SetTabStops(0, tabStops);
                    }
                    else if (UseCustomTabOffsets)
                    {
                        //Set TabStops to userDefined values
                        int wpar = CustomTabOffsets.Count;
                        float[] tabStops = new float[wpar];
                        CustomTabOffsets.CopyTo(tabStops, 0);
                        format.SetTabStops(0, tabStops);
                    }

                    // Adjust string format for Rtl controls
                    if (RightToLeft == RightToLeft.Yes)
                    {
                        format.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
                    }

                    // ListBox doesn't word-wrap its items, so neither should CheckedListBox
                    //
                    format.FormatFlags |= StringFormatFlags.NoWrap;

                    // Set Trimming to None to prevent DrawString() from whacking the entire
                    // string when there is only one character per tab included in the string.
                    format.Trimming = StringTrimming.None;

                    // Do actual drawing
                    using var brush = foreColor.GetCachedSolidBrushScope();
                    e.Graphics.DrawString(text, font, brush, stringBounds, format);
                }
                else
                {
                    TextFormatFlags flags = TextFormatFlags.Default;
                    flags |= TextFormatFlags.NoPrefix;

                    if (UseTabStops || UseCustomTabOffsets) //.. true
                    {
                        flags |= TextFormatFlags.ExpandTabs;
                    }

                    // Adjust string format for Rtl controls
                    if (RightToLeft == RightToLeft.Yes)
                    {
                        flags |= TextFormatFlags.RightToLeft;
                        flags |= TextFormatFlags.Right;
                    }

                    // Do actual drawing
                    TextRenderer.DrawText(e, text, font, stringBounds, foreColor, flags);
                }

                // Draw the focus rect if required

                if ((e.State & DrawItemState.Focus) == DrawItemState.Focus &&
                    (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
                {
                    ControlPaint.DrawBlackWhiteFocusRectangle(e.Graphics, textBounds, backColor);
                }
            }

            if (Items.Count == 0 &&
                e.Bounds.Width > 2 * BORDER_SIZE && e.Bounds.Height > 2 * BORDER_SIZE) //.. false
            {
                Color backColor = (SelectionMode != SelectionMode.None) ? e.BackColor : BackColor;
                Rectangle bounds = e.Bounds;
                Rectangle emptyRectangle = new Rectangle(
                    bounds.X + BORDER_SIZE,
                    bounds.Y,
                    bounds.Width - BORDER_SIZE,
                    bounds.Height - 2 * BORDER_SIZE); // Upper and lower borders.

                if (Focused)
                {
                    // Draw focus rectangle for virtual first item in the list if there are no items in the list.
                    Color foreColor = (SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor;
                    if (!Enabled)
                    {
                        foreColor = SystemColors.GrayText;
                    }

                    ControlPaint.DrawFocusRectangle(e.Graphics, emptyRectangle, foreColor, backColor);
                }
                else if (!Application.RenderWithVisualStyles)
                {
                    // If VisualStyles are off, rectangle needs to be explicitly erased, when focus is lost.
                    // This is because of persisting empty focus rectangle when VisualStyles are off.
                    using var brush = backColor.GetCachedSolidBrushScope();
                    e.Graphics.FillRectangle(brush, emptyRectangle);
                }
            }
        }
#endif
    }
}