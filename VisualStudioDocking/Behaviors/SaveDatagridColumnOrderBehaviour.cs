using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using VisualStudioDocking.ApplicationSettings;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.Behaviors
{
    public class SaveDatagridColumnOrderBehaviour : Behavior<DataGrid>
    {
        // An Dependency Property to pass the Name of the Setting, where the result is saved.
        public static readonly DependencyProperty SettingProperty = DependencyProperty.RegisterAttached(nameof(SettingName), typeof(string), typeof(SaveDatagridColumnOrderBehaviour));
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
        private bool DoesSettingExist(string settingName)
        {

            return Properties.Settings.Default.Properties.Cast<SettingsProperty>().Any(prop => prop.Name == settingName);
        }
        //The actual Behaviour
        protected override void OnAttached()
        {
            // Load the indexes to Datagrid on Loaded
            AssociatedObject.Loaded += (sender, e) =>
            {
                var grid = (sender as DataGrid);
                // Get the previously saved Result from my Properties.Settings. Make Sure you pass the correct setting name

                if (ToolsShared.GetRegistData(SettingName) != null && String.IsNullOrEmpty(ToolsShared.GetRegistData(SettingName)) == false)
                {    
                    var displayIndexes = ToolsShared.GetRegistData(SettingName).ToString()?.Split(',');                 
                    // var displayIndexes = Properties.Settings.Default[SettingName].ToString()?.Split(',');
                    if (displayIndexes.Count() == grid.Columns.Count())
                    {
                        for (int i = 0; i < grid.Columns.Count(); i++)
                        {
                            if (int.TryParse(displayIndexes[i], out int index))
                                grid.Columns[i].DisplayIndex = index;
                        }
                    }
                }
            };

            //Save the Values when a column i reordered.
            AssociatedObject.ColumnReordered += (sender, e) =>
            {
                var grid = (sender as DataGrid);
                List<int> displayIndexes = new List<int>();
                for (int i = 0; i < grid.Columns.Count(); i++)
                {
                    displayIndexes.Add(grid.Columns[i].DisplayIndex);
                }

                ToolsShared.WTRegedit(SettingName, string.Join(",", displayIndexes));

                /*
                //Save the Result to my Properties.Settings.
                if (DoesSettingExist(SettingName) == false)
                {
                    Properties.Settings.Default.Add(SettingName, string.Join(",", displayIndexes));
                }
                else
                {

                    Properties.Settings.Default[SettingName] = string.Join(",", displayIndexes);
                    Properties.Settings.Default.Save();
                }
                */
            };
        }
    }
}
