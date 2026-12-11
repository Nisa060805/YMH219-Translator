using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
namespace YMH219_Translator;
public class MainWindow : Window {
private readonly CeviriServisi _s = new();
private readonly ComboBox _c1 = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
private readonly ComboBox _c2 = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
private readonly TextBox _t1 = new() { Height = 150, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Watermark = "Çevrilecek metin..." };
private readonly TextBox _t2 = new() { Height = 150, IsReadOnly = true, TextWrapping = TextWrapping.Wrap, Watermark = "Çeviri sonucu..." };
private readonly Button _b1 = new() { Content = "Çevir", Width = 110 };
private readonly TextBlock _lbl = new() { Text = "Hazır.", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15,0,0,0), Foreground = Brushes.DarkGreen };
private readonly ListBox _lst = new() { Height = 120 };
public MainWindow() {
Title = "Çok Dilli Sözlük ve Çeviri - YMH219"; Width = 600; Height = 460; WindowStartupLocation = WindowStartupLocation.CenterScreen;
var bSwap = new Button { Content = "⇄", Margin = new Thickness(10,0), Width = 45 }; bSwap.Click += (s,e) => { (_c1.SelectedIndex, _c2.SelectedIndex) = (_c2.SelectedIndex, _c1.SelectedIndex); (_t1.Text, _t2.Text) = (_t2.Text, _t1.Text); };
var bClr = new Button { Content = "Temizle", Width = 110 }; bClr.Click += (s,e) => { _t1.Text = ""; _t2.Text = ""; _lbl.Text = "Temizlendi."; };
_b1.Click += async (s,e) => {
var m = (_t1.Text ?? "").Trim(); if (string.IsNullOrEmpty(m)) { _lbl.Text = "Metin giriniz!"; return; }
if (_c1.SelectedItem is not DilSecenegi d1 || _c2.SelectedItem is not DilSecenegi d2) return;
_b1.IsEnabled = false; _lbl.Text = "Çevriliyor..."; _lbl.Foreground = Brushes.DarkBlue;
try { var r = await _s.CevirAsync(m, d1.DilKodu, d2.DilKodu); _t2.Text = r; var g = new List<string> { $"[{d1.DilKodu.ToUpper()}->{d2.DilKodu.ToUpper()}] {m} = {r}" }; if (_lst.ItemsSource is IEnumerable<string> old) g.AddRange(old); _lst.ItemsSource = g; _lbl.Text = "Tamamlandı."; _lbl.Foreground = Brushes.DarkGreen; }
catch (Exception ex) { _t2.Text = "HATA: " + ex.Message; _lbl.Text = "Bağlantı hatası!"; _lbl.Foreground = Brushes.Red; }
finally { _b1.IsEnabled = true; }
};
var g1 = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,*") }; Grid.SetColumn(_c1,0); Grid.SetColumn(bSwap,1); Grid.SetColumn(_c2,2); g1.Children.AddRange(new Control[]{_c1,bSwap,_c2});
var g2 = new Grid { ColumnDefinitions = new ColumnDefinitions("*,15,*") }; Grid.SetColumn(_t1,0); Grid.SetColumn(_t2,2); g2.Children.AddRange(new Control[]{_t1,_t2});
var p1 = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 }; p1.Children.AddRange(new Control[]{_b1,bClr,_lbl});
var root = new StackPanel { Margin = new Thickness(20), Spacing = 12 }; root.Children.AddRange(new Control[]{g1,g2,p1,new TextBlock{Text="Geçmiş:",FontWeight=FontWeight.Bold},_lst});
Content = root;
var diller = new List<DilSecenegi>{ new("Türkçe","tr"), new("İngilizce","en"), new("Almanca","de"), new("Fransızca","fr"), new("İspanyolca","es"), new("Rusça","ru"), new("Arapça","ar") };
_c1.ItemsSource = diller; _c2.ItemsSource = diller; _c1.SelectedIndex = 0; _c2.SelectedIndex = 1;
}}
