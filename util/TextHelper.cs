using Godot;
using System.Text.RegularExpressions;

public static class TextHelper
{
	public static string centered(string text)
	{
		return "[center]" + text + "[/center]";
	}
	public static string bold(string text)
	{
		return "[b]" + text + "[/b]";
	}

	public static string right(string text)
	{
		return "[right]" + text + "[/right]";
	}

	public static string toolTip(string text, string toolTip)
	{
		return "[hint={" + toolTip + "}]" + text + "[/hint]";
	}
	public static string spliceText(string text, int lineLength) {
		return Regex.Replace(text, "(.{" + lineLength + "})", "$1" + System.Environment.NewLine);
	}
	public static string colorText(string text, string color) {
		return "[color=" + color + "]" + text + "[/color]";
	}
	public static string shake(string text, int level, int shakeRate) {
		return "[shake rate="+shakeRate+" level="+level+" connected=1]"+text+"[/shake]";
	}

	public static string pulse(string text) {
		return 	"[pulse freq=1.0 color=#ffffff40 ease=-2.0]"+text+"[/pulse]";
	}

	public static string colorText(string text, Color color) {
		return "[color=" + color.ToHtml() + "]" + text + "[/color]";
	}
	public static string justify(string text) {
		return "[fill]" + text + "[/fill]";
	}

}
