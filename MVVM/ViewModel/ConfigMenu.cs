using Godot;
using RoverControlApp.Core;
using RoverControlApp.MVVM.Model;
using System;
using System.CodeDom.Compiler;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

public partial class ConfigMenu : Panel
{

    [ExportGroup("Sliders")]
    [Export]
    private HSlider IndicatorBrightnessSlider = null!;
    [Export]
    private TextEdit Placeholder1 = null!;

    private Func<Task>[] SettingChangedActions = [];

    private enum ConfigSetting
    {
        IndicatorBrightness,
        Placeholder1,
        Size
    }

	public override void _Ready()
	{
        SettingChangedActions = [
            OnIndicatorBrightnessChanged,
            OnPlaceholder1Changed
        ];
	}

    public void setVisible(bool toggled_on)
    {
        Visible = toggled_on;
    }

    public void ApplyChanges()
    {
        for (int i=0; i<(int)ConfigSetting.Size; i++)
        {
            if (SettingChangedActions[i] == null) 
            {
                EventLogger.LogMessage("ConfigMenu", EventLogger.LogLevel.Error, "Null function reference");
                continue;
            }
            SettingChangedActions[i]();
        }
    }

    private async Task OnIndicatorBrightnessChanged()
    {
        MqttClasses.IndicatorBrightness brightness = new MqttClasses.IndicatorBrightness
        {
            brightness_value = (byte)IndicatorBrightnessSlider.Value
        };

        await MqttNode.Singleton.EnqueueMessageAsync(LocalSettings.Singleton.Mqtt.TopicIndicatorBrightness,
            JsonSerializer.Serialize(brightness));
    }

    private async Task OnPlaceholder1Changed()
    {
        return;
    }
}
