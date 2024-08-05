using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Behaviors
{
    public class LoadGridRowHeightBehavior : Behavior<Grid>
    {
        public static readonly DependencyProperty SettingProperty = DependencyProperty.RegisterAttached(nameof(SettingName), typeof(string), typeof(LoadGridRowHeightBehavior));
        public string SettingName
        {
            get
            {
                return (string)GetValue(SettingProperty);
            }
            set
            {
                SetValue(SettingProperty, value);
            }
        }

        protected override void OnAttached()
        {
            // Load the indexes to Datagrid on Loaded
            AssociatedObject.Loaded += (sender, e) =>
            {
                var grid = (sender as Grid);
                // Get the previously saved Result from my Properties.Settings. Make Sure you pass the correct setting name

                if (ToolsShared.GetRegistData(SettingName) != null && String.IsNullOrEmpty(ToolsShared.GetRegistData(SettingName)) == false)
                {

                    var displayIndexes = ToolsShared.GetRegistData(SettingName).ToString()?.Split(',');

                    //RowDefinitionCollection col = JsonConvert.DeserializeObject<RowDefinitionCollection>(clonedJson);

                    int i = 0;
                    foreach (RowDefinition rowdefinition in grid.RowDefinitions)
                    {

                        double p = double.Parse(displayIndexes[i]); i++;
                        rowdefinition.Height = new GridLength(
                        (double)p,
                        GridUnitType.Pixel);

                    }
                }
            };


        }
    }
}
