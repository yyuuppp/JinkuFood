using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using VisualStudioDocking.UserControls;
using VisualStudioDocking.UserControls.借貨銷帳;
using VisualStudioDocking.UserControls.客戶端作業;
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.UserControls.棧板作業;
using VisualStudioDocking.UserControls.轉入庫作業;
using VisualStudioDocking.UserControls.雜項單管理;

namespace VisualStudioDocking
{
    public class CustomDockingPanesFactory : DockingPanesFactory
    {
        protected override void AddPane(RadDocking radDocking, RadPane pane)
        {                     
            var paneModel = pane.DataContext as PaneViewModel;
            if (paneModel != null && !(paneModel.IsDocument))
            {
                RadPaneGroup group = null;
                switch (paneModel.InitialPosition)
                {
                    case DockState.DockedRight:
                        group = radDocking.SplitItems.ToList().FirstOrDefault(i => i.Control.Name == "rightGroup") as RadPaneGroup;
                        if (group != null)
                        {
                            group.Items.Add(pane);
                        }
                        return;
                    case DockState.DockedBottom:
                        group = radDocking.SplitItems.ToList().FirstOrDefault(i => i.Control.Name == "bottomGroup") as RadPaneGroup;
                        if (group != null)
                        {
                            group.Items.Add(pane);
                        }
                        return;
                    case DockState.DockedLeft:
                        group = radDocking.SplitItems.ToList().FirstOrDefault(i => i.Control.Name == "leftGroup") as RadPaneGroup;
                        if (group != null)
                        {
                            group.Items.Add(pane);
                        }
                        return;
                    case DockState.FloatingDockable:
                        var fdSplitContainer = radDocking.GeneratedItemsFactory.CreateSplitContainer();
                        group = radDocking.GeneratedItemsFactory.CreatePaneGroup();
                        fdSplitContainer.Items.Add(group);
                        group.Items.Add(pane);
                        radDocking.Items.Add(fdSplitContainer);
                        pane.MakeFloatingDockable();
                        return;
                    case DockState.FloatingOnly:
                        var foSplitContainer = radDocking.GeneratedItemsFactory.CreateSplitContainer();
                        group = radDocking.GeneratedItemsFactory.CreatePaneGroup();
                        foSplitContainer.Items.Add(group);
                        group.Items.Add(pane);
                        radDocking.Items.Add(foSplitContainer);
                        pane.MakeFloatingOnly();
                        return;
                    case DockState.DockedTop:
                    default:
                        return;
                }
            }

            base.AddPane(radDocking, pane);
        }

        protected override RadPane CreatePaneForItem(object item)
        {
            var viewModel = item as PaneViewModel;
            if (viewModel != null)
            {
                var pane = viewModel.IsDocument ? new RadDocumentPane() : new RadPane();
                pane.DataContext = item;
                
                RadDocking.SetSerializationTag(pane, viewModel.Header);
                if (viewModel.ContentType != null && viewModel.ContentType == typeof(UC_00建立入庫單))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;

                    //Binding binding = new Binding("ItemDobleClickCommand");
                    //binding.Source = obj;


                    //lblValue.SetBinding(TextBlock.TextProperty, binding);

                    //((UC_00建立入庫單)obj).SetValue(UC_00建立入庫單.ItemDobleClickCommandProperty, binding); 

                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(UC_00建立出庫單A))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;

                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(UC_00建立出庫單A2))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;

                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(UC_01建立需求單))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;

                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(U入庫單歷史))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;
                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(U入庫單管理))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;
                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(U合約管理))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;
                }
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(U雜項單管理))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;
                } 
                else if (viewModel.ContentType != null && viewModel.ContentType == typeof(U棧板租單管理))
                {
                    Object obj = Activator.CreateInstance(viewModel.ContentType, viewModel);
                    pane.Content = obj;
                } 

                else if (viewModel.ContentType != null)
                {
                    pane.Content = Activator.CreateInstance(viewModel.ContentType);
                }

                return pane;
            }

            return base.CreatePaneForItem(item);
        }

        protected override void RemovePane(RadPane pane)
        {
            pane.DataContext = null;
            pane.Content = null;
            pane.ClearValue(RadDocking.SerializationTagProperty);
            pane.RemoveFromParent();
        }
    }
}