using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace CustomCheckedListBoxFramework
{
    [ToolboxItem(true)]
    public class CustomCheckedListBox : CheckedListBox
    {
        private const Int32 BORDER_SIZE = 1;

        private Int32 _itemHeight;
        private Object[] _items;
        private CheckState[] _checkStates;

        private TextBox _searchTextBox;
        /// <summary>
        /// Determine wether the TextBox is placed at the bottom of the CheckedListBox, or at the top.
        /// <br/>
        /// I think the bottom is better, because it will less mask the text of the items.
        /// </summary>
        private readonly Boolean _placeSearchTextBoxAtBottom = true;

        private Control _previousParent;
        private Boolean _parentIsChangingWhileSearching = false;

        /// <summary>
        /// Used to set a custom color for the given item.
        /// <br/>
        /// To use the default color, return null (don't return Color.Empty).
        /// </summary>
        public Func<Object, Color?> ItemColorProvider { get; set; }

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
            if ((items != null) && (items.Count > 0))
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

        private void RemoveTextBox(Control parent)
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

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                RemoveTextBox(this.Parent);
                this.Focus();
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            if (_items == null || _checkStates == null)
                return;

            String searchToLower = _searchTextBox != null ? _searchTextBox.Text.ToLower() : null;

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
            return this.Location.X + this.ClientSize.Width - _searchTextBox.Width;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            //.. The code from .NET Core is "cleaner" than in .NET Framework so I used it to rename some variables
            //.. and make some changes having more sense.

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
                    //item = NativeGetItemText(e.Index);
                    //.. I had to create an alternative to NativeGetItemText:
                    item = GetItemTextHelper.GetItemText(Handle, e.Index);
                }

			    Rectangle bounds = e.Bounds;
                //int num = ItemHeight;
                Int32 height = e.Bounds.Height;

			    ButtonState buttonState = ButtonState.Normal;
			    //if (flat)
                if (ThreeDCheckBoxes == false)
			    {
				    buttonState |= ButtonState.Flat;
			    }
                if (e.Index < Items.Count)
                {
                    //switch (CheckedItems.GetCheckedState(e.Index))
                    //.. GetItemCheckState calls CheckedItems.GetCheckedState.
                    CheckState checkState = GetItemCheckState(e.Index);
                    switch (checkState)
                    {
                        case CheckState.Checked:
                            buttonState |= ButtonState.Checked;
                            break;
                        case CheckState.Indeterminate:
                            buttonState |= ButtonState.Checked | ButtonState.Inactive;
                            break;
                    }
                }

                CheckBoxState checkBoxState;
                Int32 idealCheckSize;
                if (Application.RenderWithVisualStyles)
                {
                    //CheckBoxState checkBoxState = CheckBoxRenderer.ConvertFromButtonState(buttonState, isMixed: false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                    //idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, checkBoxState, base.HandleInternal).Width;
                    checkBoxState = ConvertFromButtonState(buttonState, false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                    idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, checkBoxState).Width;
                }
                else
                {
                    checkBoxState = CheckBoxState.UncheckedNormal;
                    idealCheckSize = 13;
                }

			    Int32 centeringFactor = Math.Max((height - idealCheckSize) / 2, 0);
			    if (centeringFactor + idealCheckSize > bounds.Height)
			    {
				    centeringFactor = bounds.Height - idealCheckSize;
			    }

                Int32 scaledListItemStartPosition = 1;
			    Rectangle box = new Rectangle(bounds.X + scaledListItemStartPosition, bounds.Y + centeringFactor, idealCheckSize, idealCheckSize);
			    if (RightToLeft == RightToLeft.Yes)
			    {
				    box.X = bounds.X + bounds.Width - idealCheckSize - scaledListItemStartPosition;
			    }

                //.. The checkbox is drawn later.
                //if (Application.RenderWithVisualStyles)
                //{
                //    CheckBoxState checkBoxState2 = CheckBoxRenderer.ConvertFromButtonState(buttonState, isMixed: false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                //    CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.X, rectangle.Y), checkBoxState2, base.HandleInternal);
                //}
                //else
                //{
                //    ControlPaint.DrawCheckBox(e.Graphics, rectangle, buttonState);
                //}

                Int32 textX = idealCheckSize + (scaledListItemStartPosition * 2);
			    Rectangle textBounds = new Rectangle(bounds.X + textX, bounds.Y, bounds.Width - textX, bounds.Height);
			    if (RightToLeft == RightToLeft.Yes)
			    {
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
                    if (base.Enabled)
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

                Rectangle selectBounds = _selectFullItemWidth ? bounds : textBounds;
                //.. Here in the .NET Core there is a check wheter the back color has transparency or not.
			    using (Brush brush = new SolidBrush(backColor))
			    {
				    //e.Graphics.FillRectangle(brush, rectangle2);
				    e.Graphics.FillRectangle(brush, selectBounds);
			    }

                //.. Draw the checkbox.
                if (Application.RenderWithVisualStyles)
                {
                    //CheckBoxState checkBoxState2 = CheckBoxRenderer.ConvertFromButtonState(buttonState, isMixed: false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
                    //CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.X, rectangle.Y), checkBoxState2, base.HandleInternal);
                    CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(box.X, box.Y), checkBoxState);
                }
                else
                {
                    ControlPaint.DrawCheckBox(e.Graphics, box, buttonState);
                }

                //Rectangle stringBounds = new Rectangle(textBounds.X + BORDER_SIZE, textBounds.Y, textBounds.Width - BORDER_SIZE, textBounds.Height - 2);
                Rectangle stringBounds = new Rectangle(textBounds.X + BORDER_SIZE, textBounds.Y, textBounds.Width - BORDER_SIZE, textBounds.Height - 2 * BORDER_SIZE);
                Font font = Font.Height > 0 ? Font : Control.DefaultFont;
                if (UseCompatibleTextRendering)
                {
                    using (StringFormat format = new StringFormat())
                    {
                        if (UseTabStops)
                        {
                            Single tabDistance = 3.6f * Font.Height;
                            Single[] tabStops = new Single[15];
                            Single tabOffset = -textX;
                            for (int i = 1; i < tabStops.Length; i++)
                            {
                                tabStops[i] = tabDistance;
                            }

                            if (Math.Abs(tabOffset) < tabDistance)
                            {
                                tabStops[0] = tabDistance + tabOffset;
                            }
                            else
                            {
                                tabStops[0] = tabDistance;
                            }

                            format.SetTabStops(0f, tabStops);
                        }
                        else if (UseCustomTabOffsets)
                        {
                            Int32 count = CustomTabOffsets.Count;
                            Single[] tabStops = new Single[count];
                            CustomTabOffsets.CopyTo(tabStops, 0);
                            format.SetTabStops(0f, tabStops);
                        }

                        if (RightToLeft == RightToLeft.Yes)
                        {
                            format.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
                        }

                        format.FormatFlags |= StringFormatFlags.NoWrap;
                        format.Trimming = StringTrimming.None;
                        using (SolidBrush brush = new SolidBrush(foreColor))
                            e.Graphics.DrawString(text, font, brush, stringBounds, format);
                    }
                }
                else
                {
                    TextFormatFlags flags = TextFormatFlags.Default;
                    flags |= TextFormatFlags.NoPrefix;
                    if (UseTabStops || UseCustomTabOffsets)
                    {
                        flags |= TextFormatFlags.ExpandTabs;
                    }
                    if (RightToLeft == RightToLeft.Yes)
                    {
                        flags |= TextFormatFlags.RightToLeft;
                        flags |= TextFormatFlags.Right;
                    }
                    TextRenderer.DrawText(e.Graphics, text, font, stringBounds, foreColor, flags);
                }
			    if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
			    {
				    //ControlPaint.DrawFocusRectangle(e.Graphics, textBounds, foreColor, backColor);
				    ControlPaint.DrawFocusRectangle(e.Graphics, selectBounds, foreColor, backColor);
			    }
		    }

            //if (Items.Count != 0 || !AccessibilityImprovements.Level3 || e.Bounds.Width <= 2 || e.Bounds.Height <= 2)
            //{
            // return;
            //}
            //.. AccessibilityImprovements.Level3 should be true.
            //.. I don't copy the code of the entire class because it calls internal stuff.
            //.. I use the same IF as the .NET Core, which is the same (but reversed) as the one in the .NET Framework
            if (Items.Count == 0 && e.Bounds.Width > 2 * BORDER_SIZE && e.Bounds.Height > 2 * BORDER_SIZE)
            {
                Color backColor = (SelectionMode != SelectionMode.None) ? e.BackColor : BackColor;
                Rectangle bounds = e.Bounds;
                //Rectangle rectangle4 = new Rectangle(bounds2.X + BORDER_SIZE, bounds2.Y, bounds2.Width - BORDER_SIZE, bounds2.Height - 2);
                Rectangle emptyRectangle = new Rectangle(bounds.X + BORDER_SIZE, bounds.Y, bounds.Width - BORDER_SIZE, bounds.Height - 2 * BORDER_SIZE);
                if (Focused)
                {
                    Color foreColor = (SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor;
                    if (!base.Enabled)
                    {
                        foreColor = SystemColors.GrayText;
                    }
                    ControlPaint.DrawFocusRectangle(e.Graphics, emptyRectangle, foreColor, backColor);
                }
                else if (!Application.RenderWithVisualStyles)
                {
                    //.. .NET Core uses here cached SolidBrushes.
                    using (Brush brush = new SolidBrush(backColor))
                    {
                        e.Graphics.FillRectangle(brush, emptyRectangle);
                    }
                }
            }
        }

        /// <summary>
        /// Copy/paste from .NET Framework source code.
        /// </summary>
        /// <param name="state"></param>
        /// <param name="isMixed"></param>
        /// <param name="isHot"></param>
        /// <returns></returns>
        internal static CheckBoxState ConvertFromButtonState(ButtonState state, bool isMixed, bool isHot)
        {
            if (isMixed)
            {
                if ((state & ButtonState.Pushed) == ButtonState.Pushed)
                {
                    return CheckBoxState.MixedPressed;
                }
                if ((state & ButtonState.Inactive) == ButtonState.Inactive)
                {
                    return CheckBoxState.MixedDisabled;
                }
                if (isHot)
                {
                    return CheckBoxState.MixedHot;
                }
                return CheckBoxState.MixedNormal;
            }
            if ((state & ButtonState.Checked) == ButtonState.Checked)
            {
                if ((state & ButtonState.Pushed) == ButtonState.Pushed)
                {
                    return CheckBoxState.CheckedPressed;
                }
                if ((state & ButtonState.Inactive) == ButtonState.Inactive)
                {
                    return CheckBoxState.CheckedDisabled;
                }
                if (isHot)
                {
                    return CheckBoxState.CheckedHot;
                }
                return CheckBoxState.CheckedNormal;
            }
            if ((state & ButtonState.Pushed) == ButtonState.Pushed)
            {
                return CheckBoxState.UncheckedPressed;
            }
            if ((state & ButtonState.Inactive) == ButtonState.Inactive)
            {
                return CheckBoxState.UncheckedDisabled;
            }
            if (isHot)
            {
                return CheckBoxState.UncheckedHot;
            }
            return CheckBoxState.UncheckedNormal;
        }

#if false
        //.. Original "OnDrawItem" function from the .NET Framework source code

        /// <summary>Déclenche l'événement <see cref="E:System.Windows.Forms.CheckedListBox.DrawItem" />.</summary>
	    /// <param name="e">Objet <see cref="T:System.Windows.Forms.DrawItemEventArgs" /> avec les détails</param>
	    protected override void OnDrawItem(DrawItemEventArgs e)
	    {
		    if (Font.Height < 0)
		    {
			    Font = Control.DefaultFont;
		    }
		    if (e.Index >= 0)
		    {
			    object item = ((e.Index >= Items.Count) ? NativeGetItemText(e.Index) : Items[e.Index]);
			    Rectangle bounds = e.Bounds;
			    int num = ItemHeight;
			    ButtonState buttonState = ButtonState.Normal;
			    if (flat)
			    {
				    buttonState |= ButtonState.Flat;
			    }
			    if (e.Index < Items.Count)
			    {
				    switch (CheckedItems.GetCheckedState(e.Index))
				    {
				    case CheckState.Checked:
					    buttonState |= ButtonState.Checked;
					    break;
				    case CheckState.Indeterminate:
					    buttonState |= ButtonState.Checked | ButtonState.Inactive;
					    break;
				    }
			    }
			    if (Application.RenderWithVisualStyles)
			    {
				    CheckBoxState checkBoxState = CheckBoxRenderer.ConvertFromButtonState(buttonState, isMixed: false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
				    idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, checkBoxState, base.HandleInternal).Width;
			    }
			    int num2 = Math.Max((num - idealCheckSize) / 2, 0);
			    if (num2 + idealCheckSize > bounds.Height)
			    {
				    num2 = bounds.Height - idealCheckSize;
			    }
			    Rectangle rectangle = new Rectangle(bounds.X + scaledListItemStartPosition, bounds.Y + num2, idealCheckSize, idealCheckSize);
			    if (RightToLeft == RightToLeft.Yes)
			    {
				    rectangle.X = bounds.X + bounds.Width - idealCheckSize - scaledListItemStartPosition;
			    }
			    if (Application.RenderWithVisualStyles)
			    {
				    CheckBoxState checkBoxState2 = CheckBoxRenderer.ConvertFromButtonState(buttonState, isMixed: false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
				    CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.X, rectangle.Y), checkBoxState2, base.HandleInternal);
			    }
			    else
			    {
				    ControlPaint.DrawCheckBox(e.Graphics, rectangle, buttonState);
			    }
			    Rectangle rectangle2 = new Rectangle(bounds.X + idealCheckSize + scaledListItemStartPosition * 2, bounds.Y, bounds.Width - (idealCheckSize + scaledListItemStartPosition * 2), bounds.Height);
			    if (RightToLeft == RightToLeft.Yes)
			    {
				    rectangle2.X = bounds.X;
			    }
			    string text = "";
			    Color color = ((SelectionMode != 0) ? e.BackColor : BackColor);
			    Color color2 = ((SelectionMode != 0) ? e.ForeColor : ForeColor);
			    if (!base.Enabled)
			    {
				    color2 = SystemColors.GrayText;
			    }
			    Font font = Font;
			    text = GetItemText(item);
			    if (SelectionMode != 0 && (e.State & DrawItemState.Selected) == DrawItemState.Selected)
			    {
				    if (base.Enabled)
				    {
					    color = SystemColors.Highlight;
					    color2 = SystemColors.HighlightText;
				    }
				    else
				    {
					    color = SystemColors.InactiveBorder;
					    color2 = SystemColors.GrayText;
				    }
			    }
			    using (Brush brush = new SolidBrush(color))
			    {
				    e.Graphics.FillRectangle(brush, rectangle2);
			    }
			    Rectangle rectangle3 = new Rectangle(rectangle2.X + 1, rectangle2.Y, rectangle2.Width - 1, rectangle2.Height - 2);
			    if (UseCompatibleTextRendering)
			    {
				    using StringFormat stringFormat = new StringFormat();
				    if (base.UseTabStops)
				    {
					    float num3 = 3.6f * (float)Font.Height;
					    float[] array = new float[15];
					    float num4 = -(idealCheckSize + scaledListItemStartPosition * 2);
					    for (int i = 1; i < array.Length; i++)
					    {
						    array[i] = num3;
					    }
					    if (Math.Abs(num4) < num3)
					    {
						    array[0] = num3 + num4;
					    }
					    else
					    {
						    array[0] = num3;
					    }
					    stringFormat.SetTabStops(0f, array);
				    }
				    else if (base.UseCustomTabOffsets)
				    {
					    int count = base.CustomTabOffsets.Count;
					    float[] array2 = new float[count];
					    base.CustomTabOffsets.CopyTo(array2, 0);
					    stringFormat.SetTabStops(0f, array2);
				    }
				    if (RightToLeft == RightToLeft.Yes)
				    {
					    stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
				    }
				    stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
				    stringFormat.Trimming = StringTrimming.None;
				    using SolidBrush brush2 = new SolidBrush(color2);
				    e.Graphics.DrawString(text, font, brush2, rectangle3, stringFormat);
			    }
			    else
			    {
				    TextFormatFlags textFormatFlags = TextFormatFlags.Default;
				    textFormatFlags |= TextFormatFlags.NoPrefix;
				    if (base.UseTabStops || base.UseCustomTabOffsets)
				    {
					    textFormatFlags |= TextFormatFlags.ExpandTabs;
				    }
				    if (RightToLeft == RightToLeft.Yes)
				    {
					    textFormatFlags |= TextFormatFlags.RightToLeft;
					    textFormatFlags |= TextFormatFlags.Right;
				    }
				    TextRenderer.DrawText(e.Graphics, text, font, rectangle3, color2, textFormatFlags);
			    }
			    if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
			    {
				    ControlPaint.DrawFocusRectangle(e.Graphics, rectangle2, color2, color);
			    }
		    }
		    if (Items.Count != 0 || !AccessibilityImprovements.Level3 || e.Bounds.Width <= 2 || e.Bounds.Height <= 2)
		    {
			    return;
		    }
		    Color color3 = ((SelectionMode != 0) ? e.BackColor : BackColor);
		    Rectangle bounds2 = e.Bounds;
		    Rectangle rectangle4 = new Rectangle(bounds2.X + 1, bounds2.Y, bounds2.Width - 1, bounds2.Height - 2);
		    if (Focused)
		    {
			    Color foreColor = ((SelectionMode != 0) ? e.ForeColor : ForeColor);
			    if (!base.Enabled)
			    {
				    foreColor = SystemColors.GrayText;
			    }
			    ControlPaint.DrawFocusRectangle(e.Graphics, rectangle4, foreColor, color3);
		    }
		    else if (!Application.RenderWithVisualStyles)
		    {
			    using (Brush brush3 = new SolidBrush(color3))
			    {
				    e.Graphics.FillRectangle(brush3, rectangle4);
			    }
		    }
	    }
#endif
    }
}