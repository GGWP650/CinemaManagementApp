using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CinemaManagementApp.Views
{
    public partial class TimePicker : UserControl
    {
        public static readonly DependencyProperty SelectedTimeProperty =
            DependencyProperty.Register("SelectedTime", typeof(TimeSpan), typeof(TimePicker),
            new FrameworkPropertyMetadata(DateTime.Now.TimeOfDay,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSelectedTimeChanged));

        public TimeSpan SelectedTime
        {
            get => (TimeSpan)GetValue(SelectedTimeProperty);
            set => SetValue(SelectedTimeProperty, value);
        }

        public TimePicker()
        {
            InitializeComponent();

            // Заполняем часы (0-23)
            for (int i = 0; i < 24; i++)
            {
                HoursComboBox.Items.Add(i.ToString("D2"));
            }

            // Заполняем минуты (0-59)
            for (int i = 0; i < 60; i++)
            {
                MinutesComboBox.Items.Add(i.ToString("D2"));
            }

            // Устанавливаем текущее время по умолчанию
            SetTime(DateTime.Now.TimeOfDay);
        }

        private static void OnSelectedTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TimePicker timePicker && e.NewValue is TimeSpan time)
            {
                timePicker.SetTime(time);
            }
        }

        private void SetTime(TimeSpan time)
        {
            // Блокируем события во время обновления
            HoursComboBox.SelectionChanged -= HoursComboBox_SelectionChanged;
            MinutesComboBox.SelectionChanged -= MinutesComboBox_SelectionChanged;

            try
            {
                HoursComboBox.SelectedItem = time.Hours.ToString("D2");
                MinutesComboBox.SelectedItem = time.Minutes.ToString("D2");
            }
            finally
            {
                // Восстанавливаем обработчики
                HoursComboBox.SelectionChanged += HoursComboBox_SelectionChanged;
                MinutesComboBox.SelectionChanged += MinutesComboBox_SelectionChanged;
            }
        }

        private void UpdateSelectedTime()
        {
            if (HoursComboBox.SelectedItem != null &&
                MinutesComboBox.SelectedItem != null &&
                int.TryParse(HoursComboBox.SelectedItem.ToString(), out int hours) &&
                int.TryParse(MinutesComboBox.SelectedItem.ToString(), out int minutes))
            {
                try
                {
                    var newTime = new TimeSpan(hours, minutes, 0);
                    if (SelectedTime != newTime)
                    {
                        SelectedTime = newTime;
                    }
                }
                catch
                {
                    // Игнорируем недопустимые значения
                }
            }
        }

        private void HoursComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSelectedTime();
        }

        private void MinutesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSelectedTime();
        }
    }
}