using RefreshRateWpfApp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace RefreshRateAndResolutionChanger.Resources
{
    public class BoolToVisibilityHiddenConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool val = (bool)value;
            return val ? Visibility.Visible : Visibility.Hidden;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (Visibility)value == Visibility.Visible;
        }
    }


    public class BoolToVisibilityCollapsedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool val = (bool)value;
            return val ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (Visibility)value == Visibility.Visible;
        }
    }

    public class DisableTestButtonConverter : IMultiValueConverter
    {
        //public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    var  currentMonitor = (RefreshDataModel)value[0];
        //    List<MonitorInfo> monitorList = (List<MonitorInfo>)value[1];

        //    return monitorList.Select(a=>a.IdName).Contains(currentMonitor.MonitorIdName);
        //}

        public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value[0] is RefreshDataModel item && value[1] is List<MonitorInfo> monitors))
                return false;

            // Jeśli w systemie jest więcej niż 1 taki sam model -> musi zgadzać się i IdName, i DisplayName
            if (monitors.Count(m => m.IdName == item.MonitorIdName) > 1)
            {
                return monitors.Any(m => m.IdName == item.MonitorIdName && m.DisplayName == item.MonitorDisplay);
            }

            // Dla pojedynczego modelu -> wystarczy, że jest podpięty
            return monitors.Any(m => m.IdName == item.MonitorIdName);
        }


        public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}