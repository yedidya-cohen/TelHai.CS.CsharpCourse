using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telhai.CS.CsharpCourse._05_Wpflinq.Models;

namespace Telhai.CS.CsharpCourse._05_Wpflinq
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Song> _songs = new List<Song>();
        public MainWindow()
        {
            InitializeComponent();
            this.songsListBox.SelectionChanged += SongsListBox_SelectionChanged;
        }

        private void SongsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (songsListBox.Items.Count > 0)
            //{
            //    this.Title = songsListBox.SelectedItem.ToString();
            //    lbl.Content = songsListBox.SelectedItem.ToString();
            //}
        }

        int index = 0;
        private void bth1_Click(object sender, RoutedEventArgs e)
        {
            index++;
            this.songsListBox.Items.Add("Item_" + index);
        }

        
        private void bth2_Click(object sender, RoutedEventArgs e)
        {
            
            var rangeList =  _songs
                .Where(s => s.Duration > 1f && s.Duration < 2.5f)
                .OrderBy(s => s.Duration);

            songsListBox.Items.Clear();
            foreach(Song s in rangeList)
            {
                songsListBox.Items.Add(s);
            }
        }

        private void bth3_Click(object sender, RoutedEventArgs e)
        {
             _songs = RandomSongService.Instance.GenerateSongs(50);
            foreach (var item in _songs)
            {
                songsListBox.Items.Add(item);
            }
        }

        private void bt4_Click(object sender, RoutedEventArgs e)
        {
            
            var selected = songsListBox.SelectedItem as Song;
            if (selected == null)
            {
                return;
            }
            _songs.Remove(selected);
            songsListBox.Items.Remove(selected);
            

        }
    }
}