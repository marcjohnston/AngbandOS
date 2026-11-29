// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

internal sealed class RangedWidget : Widget, IGetKey, IToJson, ISaveGameState
{
    #region State Data
    private string _text;
    private ColorEnum _color;
    #endregion

    public RangedWidget(Game game, RangedWidgetGameConfiguration gameConfiguration) : base(game)
    {
        Key = gameConfiguration.GetKey;
        Ranges = gameConfiguration.Ranges;
        IntValueName = gameConfiguration.IntValueName;
        DefaultText = gameConfiguration.DefaultText;
        DefaultColor = gameConfiguration.DefaultColor;
        X = gameConfiguration.X;
        Y = gameConfiguration.Y;
        Width = gameConfiguration.Width;
        JustificationEnumValue = gameConfiguration.JustificationEnumValue;
        ChangeTrackerNames = gameConfiguration.ChangeTrackerNames;
        _text = DefaultText;
        _color = DefaultColor;
    }

    public GameStateBag? SaveGame(SaveGameState saveGameState)
    {
        return new DictionaryGameStateBag(
            (nameof(_text), saveGameState.CreateGameStateBag(_text)),
            (nameof(_color), saveGameState.CreateGameStateBag(_color))
        );
    }

    public string Key { get; }

    public string GetKey => Key;

    public void Bind()
    {
        ChangeTrackers = Game.SingletonRepository.GetNullable<IChangeTracker>(ChangeTrackerNames);
        Justification = Game.SingletonRepository.GetFromEnum<Justification, JustificationsEnum>(JustificationEnumValue);
        IntValue = Game.SingletonRepository.Get<IIntValue>(IntValueName);

        // Validate the sort order for the Ranges; from smallest startValue to largest.
        if (!Game.ValidateTupleSorting<(int startValue, string text, ColorEnum color)>(Ranges, (a, b) => a.startValue > b.startValue))
        {
            throw new Exception($"The ranges specified for the {GetType().Name} are not sorted in descending order by startValue.");
        }
    }
    public void RestoreGame(RestoreGameState restoreGameState) 
    { 
        _text = restoreGameState.GetByKey(nameof(_text)).GetString();
        _color = restoreGameState.GetByKey(nameof(_color)).GetEnum<ColorEnum>();
    }
    public void InitializationComplete() { }

    /// <summary>
    /// Returns the name of the property that participates in change tracking.  This property is used to bind the <see cref="ChangeTrackers"/> property during the bind phase.
    /// </summary>
    public string[]? ChangeTrackerNames { get; } = null;

    /// <summary>
    /// Returns the x-coordinate on the <see cref="View"/> where the widget will be drawn.
    /// </summary>
    public int X { get; }

    /// <summary>
    /// Returns the y-coordinate on the <see cref="View"/> where the widget will be drawn.
    /// </summary>
    public int Y { get; }

    /// <summary>
    /// Returns the width of the widget.  A width that is equal to the length of the <see cref="Text"/> property is returned by default.
    /// </summary>
    public int? Width { get; } = null;

    /// <summary>
    /// Returns the <see cref="Justification"/> object to be used to justify the text within the <see cref="Width"/> of the <see cref="LabelWidget"/>.  This property is bound using
    /// the <see cref="JustificationName"/> property during the bind phase.
    /// </summary>
    private Justification Justification { get; set; }

    /// <summary>
    /// Returns the name of the <see cref="Justification"/> object to be used to justify the text within the <see cref="Width"/> of the <see cref="LabelWidget" />.  This property
    /// is used to bind the <see cref="Justification"/> property.  Defaults to <see cref="LeftJustification"/>.
    /// </summary>
    public JustificationsEnum JustificationEnumValue { get; }

    /// <summary>
    /// Returns an array of tuples that specify the text and color to render for a range of values.  The <paramref name="startValue"/> element specifies the smallest (or start) value of the range.  Ranges must be sorted in
    /// descending order (from the largest value to the smallest).  This sorting is validated once upon first usage.  If the value is larger than the first range, the first range will match.  If the value is smaller than the last range specified, the
    /// <see cref="DefaultText"/> and <see cref="DefaultColor"/> will be used.  Duplicate <paramref name="startValue"/> element cannot be used and will fail the sort validation.
    /// </summary>
    public (int startValue, string textToRender, ColorEnum color)[] Ranges { get; }

    public string IntValueName { get; }
    public IIntValue IntValue { get; private set; }

    /// <summary>
    /// Returns the text to be rendered for the widget.
    /// </summary>
    public string Text => _text;

    /// <summary>
    /// Returns the color that the widget <see cref="Text"/> will be drawn.  Returns the color white by default.
    /// </summary>
    public ColorEnum Color => _color;

    /// <summary>
    /// Returns the text to be rendered, when none of the ranges apply.  Returns an empty string, by default.
    /// </summary>
    private string DefaultText { get; } = "";

    /// <summary>
    /// Returns the color for the <see cref="Text"/> to be rendered in when none of the ranges apply.  Returns the color white, by default.
    /// </summary>
    private ColorEnum DefaultColor { get; } = ColorEnum.White;

    public override void Update()
    {
        // Grab a copy of the value so that we do not retrieve it for every range.
        int intValue = IntValue.GetIntValue;

        // Apply the default text and color.
        (string text, ColorEnum color) found = (DefaultText, DefaultColor);

        // Scan the ranges for the first valid range.
        foreach ((int startValue, string textToRender, ColorEnum color) in Ranges)
        {
            if (intValue >= startValue)
            {
                found = (textToRender, color);
                break;
            }
        }

        // Check to see if the value has changed.
        if (found.text != _text || found.color != _color)
        {
            // Update the exposed value and color.
            _text = found.text;
            _color = found.color;

            Invalidate();
        }

        base.Update();
    }
    public string ToJson()
    {
        RangedWidgetGameConfiguration rangedWidgetGameConfiguration = new RangedWidgetGameConfiguration()
        {
            Key = Key,
            Ranges = Ranges,
            IntValueName = IntValueName,
            DefaultText = DefaultText,
            DefaultColor = DefaultColor,
            X = X,
            Y = Y,
            Width = Width,
            JustificationEnumValue = JustificationEnumValue,
            ChangeTrackerNames = ChangeTrackerNames,
        };
        return JsonSerializer.Serialize(rangedWidgetGameConfiguration, Game.GetJsonSerializerOptions());
    }

    /// <summary>
    /// Paint the widget on the screen.  No checks or resets of the validation status are or should be performed during this method.
    /// </summary>
    protected override void Paint()
    {
        string justifiedText = Text;
        justifiedText = Justification.Format(justifiedText, Width ?? justifiedText.Length);
        Game.Screen.Print(Color, justifiedText, Y, X);
    }
}
