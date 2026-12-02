// AngbandOS: 2022 Marc Johnston
//
// This game is released under the “Angband License”, defined as: “© 1997 Ben Harrison, James E.
// Wilson, Robert A. Koeneke This software may be copied and distributed for educational, research,
// and not for profit purposes provided that this copyright and statement are included in all such
// copies. Other copyrights may also apply.”
namespace AngbandOS.Core;

/// <summary>
/// 
/// </summary>
/// <remarks>
/// </remarks>
internal partial class SaveGameState
{
    /// <summary>
    /// Represents a dictionary that tracks the ID for a serialized object by the object.  Serialized objects are assigned an integer ID when they are serialized.
    /// Future references to the object use the ID in the serialized data stream. Object ID 0 is reserved for the null object so IDs start at 1.
    /// </summary>
    private Dictionary<object, int> ObjectToIdDictionary = new Dictionary<object, int>();

    private Dictionary<int, bool> ObjectReferenceCountDictionary = new Dictionary<int, bool>(); // TODO: Do we still need this.

    /// <summary>
    /// Returns the object ID for a reference to an existing object, if the object already exists.  If a reference is issued, the reference count for the object is also incremented. 
    /// </summary>
    /// <param name="value"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool TryGetReferenceId(object value, out int id)
    {
        if (ObjectToIdDictionary.TryGetValue(value, out id))
        {
            ObjectReferenceCountDictionary[id] = true;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Registers an object with the dictionary and returns the ID for the object.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <remarks>
    /// The object id algorithm (to keep the ID unique, using the next available ID for every subsequent call) is embedded in this method.
    /// </remarks>
    private int RegisterObject(object value)
    {
        int objectId = ObjectToIdDictionary.Count + 1; // Object ID 0 is the null object.  IDs of non-null objects start at 1.
        ObjectToIdDictionary.Add(value, objectId);
        return objectId;
    }

    #region Bit-wise Boolean Packing
    public GameStateBag CreateGameStateBag(bool a, bool b)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0));
        return new ByteValueGameStateBag(value);
    }
    public GameStateBag CreateGameStateBag(bool a, bool b, bool c)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0));
        return new ByteValueGameStateBag(value);
    }

    public GameStateBag CreateGameStateBag(bool a, bool b, bool c, bool d)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0) | (d ? 1 << 3 : 0));
        return new ByteValueGameStateBag(value);
    }
    public GameStateBag CreateGameStateBag(bool a, bool b, bool c, bool d, bool e)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0) | (d ? 1 << 3 : 0) | (e ? 1 << 4 : 0));
        return new ByteValueGameStateBag(value);
    }
    public GameStateBag CreateGameStateBag(bool a, bool b, bool c, bool d, bool e, bool f)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0) | (d ? 1 << 3 : 0) | (e ? 1 << 4 : 0) | (f ? 1 << 5 : 0));
        return new ByteValueGameStateBag(value);
    }
    public GameStateBag CreateGameStateBag(bool a, bool b, bool c, bool d, bool e, bool f, bool g)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0) | (d ? 1 << 3 : 0) | (e ? 1 << 4 : 0) | (f ? 1 << 5 : 0) | (g ? 1 << 6 : 0));
        return new ByteValueGameStateBag(value);
    }
    public GameStateBag CreateGameStateBag(bool a, bool b, bool c, bool d, bool e, bool f, bool g, bool h)
    {
        byte value = (byte)((a ? 1 << 0 : 0) | (b ? 1 << 1 : 0) | (c ? 1 << 2 : 0) | (d ? 1 << 3 : 0) | (e ? 1 << 4 : 0) | (f ? 1 << 5 : 0) | (g ? 1 << 6 : 0) | (h ? 1 << 7 : 0));
        return new ByteValueGameStateBag(value);
    }
    #endregion

    #region Object Creation with Polymorphic Type Support
    private byte? DetermineDerivedId(Type actualType, params Type[] derivedTypes)
    {
#if DEBUG
        if (derivedTypes.Length > 255)
        {
            throw new Exception("Too many derivedTypes");
        }
#endif
        if (derivedTypes.Length == 0)
        {
            return null;
        }

        byte id = 0;
        foreach (Type derivedType in derivedTypes)
        {
#if DEBUG
            // Ensure the type sent on the parameter list is valid.
            if (!IsCompatible(actualType, derivedType))
            {
                throw new InvalidOperationException($"{actualType.FullName} is not assignable to {derivedType.FullName}");
            }
#endif

            if (actualType == derivedType)
            {
                return id;
            }
            id++;
        }
        throw new Exception($"{actualType.Name} does not match any derived type");
    }

    private static bool IsCompatible(Type actualType, Type derivedType) => actualType.IsAssignableFrom(derivedType) || (actualType.BaseType != null && IsCompatible(actualType.BaseType, derivedType));

    /// <summary>
    /// Serializes a game object.  Use this overload when the object is a configured object like mutations, or scripts.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="allowConstruction"></param>
    /// <returns></returns>
    public GameStateBag CreateSystemObjectGameStateBag(IGetKey? value)
    {
        // Check if the object is null, we return a null object.
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new SystemObjectGameStateBag(value.GetKey);
    }

    public GameStateBag CreateSystemObjectsGameStateBag(IGetKey[]? values)
    {
        if (values is null)
        {
            return new NullValueGameStateBag();
        }
        GameStateBag[] gameStateBags = values.Select(_value => CreateSystemObjectGameStateBag(_value)).ToArray();
        return new ListGameStateBag(gameStateBags);
    }

    public GameStateBag CreateDerivedGameStateBag(ISaveGameState? value, params Type[] derivedTypes)
    {
        return PrivateCreateDerivedGameStateBag(value, true, derivedTypes);
    }

    /// <summary>
    /// Creates a reference to an object game state bag with support for polymorphism.  This is accomplished by generating a code that tracks which derived object was serialized.  The order of the supplied types on the <paramref name="derivedTypes"/> (base-0) 
    /// is used to generated the derived code.  If no derived types are specified, a null derived code is generated, no debug mode type checking is performed and the object cannot be constructed.  If one type is supplied, a default null derived code is generated and debug mode type checking is
    /// performed.  In debug mode, a validation step is performed to ensure every derived type specified in the <paramref name="derivedTypes"/> has a common super-type of the value.  This help prevent coding errors.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="allowConstruction">Specify true to require the object to have already been serialized and require the output to be either null or a <see cref="ReferenceGameStateBag"/>.</param>
    /// <param name="derivedTypes">Provide all of the compatible (derived types).  If none or only one is provided, a null derived code will be generated; otherwise, the derived code will be equal to the position (base-0) of the type specified.</param>
    /// <returns></returns>
    private GameStateBag PrivateCreateDerivedGameStateBag(ISaveGameState? value, bool allowConstruction, params Type[] derivedTypes)
    {
        // Check if the object is null, we return a null object.
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        // If the object exists, we return a reference pointer object.
        if (TryGetReferenceId(value, out int existingId))
        {
            return new ReferenceGameStateBag(existingId);
        }

        if (!allowConstruction)
        {
            return new SystemObjectGameStateBag(value.GetType().Name);  
            //throw new Exception("Derived type expected.  Cannot serialize reference not previously serialized because construction during deserialization disallowed.");
        }

        // We need to register this object to the dictionary before we serialize the object to prevent recursion.
        int objectId = RegisterObject(value);

        // We need to make the call to the object to perform serialization because this object explicitly has serialization implemented.
        DictionaryGameStateBag? gameStateBag = (DictionaryGameStateBag?)value.SaveGame(this);

        // Now we need to support polymorphism.  We need to determine which type of object based on the types provided in the parameter list.  We only store the index of the 
        // conforming type as it is present on the parameter list with the first index being derived ID#0 (base-0).
        byte? derivedId = DetermineDerivedId(value.GetType(), derivedTypes);

        // Now we return the derived object.
        return new DerivedObjectGameStateBag(objectId, derivedId, gameStateBag);
    }

    public GameStateBag CreateDerivedGameStateBag(IEnumerable<ISaveGameState?>? value, params Type[] derivedTypes)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (ISaveGameState? item in value)
        {
            gameStateBags.Add(CreateDerivedGameStateBag(item, derivedTypes));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateDerivedGameStateBag(ISaveGameState[][]? value, params Type[] derivedTypes)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (ISaveGameState[] item in value)
        {
            gameStateBags.Add(CreateDerivedGameStateBag(item, derivedTypes));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(DateTime? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new DateTimeValueGameStateBag(value.Value);
    }

    public GameStateBag CreateGameStateBag(DateTimeOffset? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new DateTimeOffsetValueGameStateBag(value.Value);
    }


    public GameStateBag CreateGameStateBag(TimeSpan? value)
    {
        if (value is null)
        {

            return new NullValueGameStateBag();
        }

        return new TimeSpanValueGameStateBag(value.Value);
    }

    public GameStateBag CreateTupleGameStateBag(params GameStateBag[] items)
    {
        List<(string, GameStateBag)> tupleList = new List<(string, GameStateBag)>();
        int index = 1;
        foreach (GameStateBag item in items)
        {
            tupleList.Add(($"Item{index}", item));
            index++;
        }
        return new DictionaryGameStateBag(tupleList.ToArray());
    }

    public GameStateBag CreateTuplesGameStateBag<T1, T2>((T1, T2)[]? items, Func<T1, GameStateBag> createGameStateBag1, Func<T2, GameStateBag> createGameStateBag2)
    {
        if (items is null)
        {
            return new NullValueGameStateBag();
        }

        List<GameStateBag> tupleList = new List<GameStateBag>();
        foreach ((T1 item1, T2 item2) in items)
        {
            GameStateBag gameStateBag1 = createGameStateBag1(item1);
            GameStateBag gameStateBag2 = createGameStateBag2(item2);
            GameStateBag tupleGameStateBag = CreateTupleGameStateBag(gameStateBag1, gameStateBag2);
            tupleList.Add(tupleGameStateBag);
        }
        return new ListGameStateBag(tupleList.ToArray());
    }

    public GameStateBag CreateTuplesGameStateBag<T1, T2, T3>((T1, T2, T3)[]? items, Func<T1, GameStateBag> createGameStateBag1, Func<T2, GameStateBag> createGameStateBag2, Func<T3, GameStateBag> createGameStateBag3)
    {
        if (items is null)
        {
            return new NullValueGameStateBag();
        }

        List<GameStateBag> tupleList = new List<GameStateBag>();
        foreach ((T1 item1, T2 item2, T3 item3) in items)
        {
            GameStateBag gameStateBag1 = createGameStateBag1(item1);
            GameStateBag gameStateBag2 = createGameStateBag2(item2);
            GameStateBag gameStateBag3 = createGameStateBag3(item3);
            GameStateBag tupleGameStateBag = CreateTupleGameStateBag(gameStateBag1, gameStateBag2, gameStateBag3);
            tupleList.Add(tupleGameStateBag);
        }
        return new ListGameStateBag(tupleList.ToArray());
    }

    public GameStateBag CreateGameStateBag(string? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new StringValueGameStateBag(value);
    }

    public GameStateBag CreateGameStateBag(byte? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new ByteValueGameStateBag(value.Value);
    }
    public GameStateBag CreateGameStateBag(char? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new CharValueGameStateBag(value.Value);
    }
    public GameStateBag CreateGameStateBag(decimal? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new DecimalValueGameStateBag(value.Value);
    }
    public GameStateBag CreateGameStateBag(ulong? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new UlongValueGameStateBag(value.Value);
    }

    public GameStateBag CreateGameStateBag(int? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new IntValueGameStateBag(value.Value);
    }

    public GameStateBag CreateGameStateBag(bool? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new BoolValueGameStateBag(value.Value);
    }

    public GameStateBag CreateGameStateBag(Enum? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new IntValueGameStateBag((int)(object)value);
    }

    public GameStateBag CreateGameStateBag(int[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (int item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(Enum[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (Enum item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(char[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new CharArrayGameStateBag(value);
    }

    public GameStateBag CreateGameStateBag(byte[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        return new ByteArrayGameStateBag(value);
    }

    public GameStateBag CreateGameStateBag(bool[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (bool item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(byte[][]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (byte[] item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(string[]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (string item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }

    public GameStateBag CreateGameStateBag(string[][]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (string[] item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }


    public GameStateBag CreateGameStateBag(bool[][]? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        var gameStateBags = new List<GameStateBag>();
        foreach (bool[] item in value)
        {
            gameStateBags.Add(CreateGameStateBag(item));
        }
        return new ListGameStateBag(gameStateBags.ToArray());
    }
    #endregion

    public GameStateBag CreateGameStateBag(object? value)
    {
        if (value is null)
        {
            return new NullValueGameStateBag();
        }

        if (value is ISaveGameState gameSerializable)
        {
            if (TryGetReferenceId(gameSerializable, out int existingId))
            {
                return new ReferenceGameStateBag(existingId);
            }

            // We need to register this object to the dictionary before we serialize the object to prevent recursion.
            int objectId = RegisterObject(value);
            DictionaryGameStateBag? gameStateBag = (DictionaryGameStateBag?)gameSerializable.SaveGame(this);
            return new ObjectGameStateBag(objectId, gameSerializable.GetType().Name, gameStateBag);
        }

        if (value is ISaveGameState[][] arrayOfArrayOfIGameSerialize)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (ISaveGameState[] item in arrayOfArrayOfIGameSerialize)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        if (value is IEnumerable<ISaveGameState> enumerableOfIGameSerialize)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (ISaveGameState item in enumerableOfIGameSerialize)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        if (value is DateTime dateTimeValue)
        {
            return new DateTimeValueGameStateBag(dateTimeValue);
        }

        if (value is TimeSpan timeSpanValue)
        {
            return new TimeSpanValueGameStateBag(timeSpanValue);
        }

        if (value is string stringValue)
        {
            return new StringValueGameStateBag(stringValue);
        }

        if (value is byte byteValue)
        {
            return new ByteValueGameStateBag(byteValue);
        }

        if (value is char charValue)
        {
            return new CharValueGameStateBag(charValue);
        }

        if (value is decimal decimalValue)
        {
            return new DecimalValueGameStateBag(decimalValue);
        }

        if (value is ulong ulongValue)
        {
            return new UlongValueGameStateBag(ulongValue);
        }

        if (value is int intValue)
        {
            return new IntValueGameStateBag(intValue);
        }

        if (value is bool boolValue)
        {
            return new BoolValueGameStateBag(boolValue);
        }

        if (value is Enum)
        {
            return new IntValueGameStateBag((int)value);    
        }

        // char[]
        if (value is char[] charArray)
        {
            return new CharArrayGameStateBag(charArray);
        }

        // int[]
        if (value is int[] intArray)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (int item in intArray)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // bool[][]
        if (value is bool[][] arrayOfBools)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (bool[] item in arrayOfBools)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // bool[]
        if (value is bool[] bools)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (bool item in bools)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // byte[][]
        if (value is byte[][] arrayOfBytes)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (byte[] item in arrayOfBytes)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // byte[]
        if (value is byte[] bytes)
        {
            return new ByteArrayGameStateBag(bytes);
        }

        // string[][]
        if (value is string[][] arrayOfStrings)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (string[] item in arrayOfStrings)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // string[]
        if (value is string[] strings)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (string item in strings)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        // enum[]
        if (value is ColorEnum[] colorEnums)
        {
            var gameStateBags = new List<GameStateBag>();
            foreach (ColorEnum item in colorEnums)
            {
                gameStateBags.Add(CreateGameStateBag(item));
            }
            return new ListGameStateBag(gameStateBags.ToArray());
        }

        Type type = value.GetType();
        throw new Exception($"{type.Name} serialization not supported.");
    }
}

