namespace CustomCheckedListBoxCore
{
    /// <summary>
    /// Alternative to the function "GetSolidBrushScope" in the class "GdiPlusCache".
    /// </summary>
    internal class CachedSolidBrushHelper
    {
        private static Dictionary<Color, SolidBrush> _cache = new Dictionary<Color, SolidBrush>();

        public static SolidBrush GetSolidBrush(Color color)
        {
            if (color.IsKnownColor)
            {
                if (color.IsSystemColor)
                    return (SolidBrush)SystemBrushes.FromSystemColor(color);

                SolidBrush? solidBrush = (SolidBrush?)BrushFromKnownColor(color.ToKnownColor());
                if (solidBrush != null)
                    return solidBrush;
            }

            //.. If the brush doesn't exist, it's created and kept in a simple cache.
            SolidBrush? cached;
            if (_cache.TryGetValue(color, out cached) == false)
            {
                cached = new SolidBrush(color);
                _cache.Add(color, cached);
            }
            return cached;
        }

        /// <summary>
        /// I kept the exact same function as it is in the .NET Core source code.
        /// It's a non exhaustive list, so it's possible to reference all the Brushes.
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        private static Brush? BrushFromKnownColor(KnownColor color) => color switch
        {
            // Starting with the expected most common
            KnownColor.Black => Brushes.Black,
            KnownColor.White => Brushes.White,
            KnownColor.Gray => Brushes.Gray,
            KnownColor.Red => Brushes.Red,
            KnownColor.Green => Brushes.Green,
            KnownColor.Blue => Brushes.Blue,
            KnownColor.Yellow => Brushes.Yellow,
            KnownColor.Brown => Brushes.Brown,
            KnownColor.LightGray => Brushes.LightGray,
            KnownColor.LightGreen => Brushes.LightGreen,
            KnownColor.LightBlue => Brushes.LightBlue,
            KnownColor.LightYellow => Brushes.LightYellow,
            KnownColor.DarkGray => Brushes.DarkGray,
            KnownColor.DarkRed => Brushes.DarkRed,
            KnownColor.DarkGreen => Brushes.DarkGreen,
            KnownColor.DarkBlue => Brushes.DarkBlue,
            KnownColor.Transparent => Brushes.Transparent,
            _ => null
        };

#if false
        //.. Original function from the .NET Core source code

        private static SolidBrushCache.Scope GetSolidBrushScope(Color color)
        {
            if (color.IsKnownColor)
            {
                SolidBrush? solidBrush = color.IsSystemColor
                    ? (SolidBrush?)SystemBrushes.FromSystemColor(color)
                    : (SolidBrush?)BrushFromKnownColor(color.ToKnownColor());

                if (solidBrush is not null)
                {
                    return new SolidBrushCache.Scope(solidBrush);
                }
            }

            return BrushCache.GetEntry(color);
        }

        private static Brush? BrushFromKnownColor(KnownColor color) => color switch
        {
            // Starting with the expected most common
            KnownColor.Black => Brushes.Black,
            KnownColor.White => Brushes.White,
            KnownColor.Gray => Brushes.Gray,
            KnownColor.Red => Brushes.Red,
            KnownColor.Green => Brushes.Green,
            KnownColor.Blue => Brushes.Blue,
            KnownColor.Yellow => Brushes.Yellow,
            KnownColor.Brown => Brushes.Brown,
            KnownColor.LightGray => Brushes.LightGray,
            KnownColor.LightGreen => Brushes.LightGreen,
            KnownColor.LightBlue => Brushes.LightBlue,
            KnownColor.LightYellow => Brushes.LightYellow,
            KnownColor.DarkGray => Brushes.DarkGray,
            KnownColor.DarkRed => Brushes.DarkRed,
            KnownColor.DarkGreen => Brushes.DarkGreen,
            KnownColor.DarkBlue => Brushes.DarkBlue,
            KnownColor.Transparent => Brushes.Transparent,
            _ => null
        };
#endif
    }
}