using Godot;
using System;

[GlobalClass, Tool]
public partial class OptionalIntResource : Resource
{
    [Export]
    private bool _hasValue;
    [Export]
    private int _value;

    public bool HasValue => _hasValue;
    public int GetValue()
    {
        return _hasValue ? _value : default;
    }
}
