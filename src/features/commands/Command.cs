#region

using static plugin.handlers.Registry;
using UnityEngine;
using UnityEngine.SceneManagement;

#endregion

namespace plugin.features.commands;

public class Command : MonoBehaviour
{
    public string commandName { get; }
    public string category { get; }
    public string description { get; }
    public KeyCode keycode { get; }

    public Command(string name, string category, string description, KeyCode keycode = KeyCode.None) {
        this.commandName = name;
        this.category = category;
        this.description = description;   
        this.keycode = keycode;
    }
    public Command(string name, string category, string description) : this(name, category, description, KeyCode.None) { }
}