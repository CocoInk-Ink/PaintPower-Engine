using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using PaintPower.ProjectSystem;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;

namespace PaintPower.ProjectSystem.SpriteEditor;

public partial class SpriteCardList : UserControl
{
    private ObservableCollection<PaintSprite>? _sprites;
    private Border? _selectedCard;
    private readonly Dictionary<PaintSprite, Image> _thumbnailImages = new();

    public PaintSprite? SelectedSprite { get; private set; }

    public event Action<PaintSprite>? SpriteSelected;
    public event Action<PaintSprite>? SpriteDoubleTapped;

    public ObservableCollection<PaintSprite>? Sprites
    {
        get => _sprites;
        set
        {
            if (_sprites is not null)
                _sprites.CollectionChanged -= OnSpritesChanged;

            _sprites = value;
            SpriteItems.ItemsSource = value;

            if (_sprites is not null)
                _sprites.CollectionChanged += OnSpritesChanged;

            ClearSelection();
        }
    }

    public SpriteCardList()
    {
        InitializeComponent();
    }

    private void OnSpritePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border { DataContext: PaintSprite sprite } card &&
            e.GetCurrentPoint(card).Properties.IsLeftButtonPressed)
        {
            card.Focus();
            SelectSprite(sprite, card);
        }
    }

    private void OnSpriteDoubleTapped(object? sender, RoutedEventArgs e)
    {
        if (sender is Border { DataContext: PaintSprite sprite } card)
        {
            SelectSprite(sprite, card);
            SpriteDoubleTapped?.Invoke(sprite);
        }
    }

    private void OnSpriteKeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is Border { DataContext: PaintSprite sprite } card &&
            e.Key is Key.Enter or Key.Space)
        {
            SelectSprite(sprite, card);
            e.Handled = true;
        }
    }

    private void OnThumbnailAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Image image && image.DataContext is PaintSprite sprite)
        {
            _thumbnailImages[sprite] = image;
            LoadThumbnail(image, sprite);
        }
    }

    private void OnSpritesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (SelectedSprite is not null && _sprites?.Contains(SelectedSprite) != true)
            ClearSelection();

        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var image in _thumbnailImages.Values)
                ClearThumbnail(image);
            _thumbnailImages.Clear();
        }
        else if (e.OldItems is not null)
        {
            foreach (PaintSprite sprite in e.OldItems)
            {
                if (_thumbnailImages.Remove(sprite, out var image))
                    ClearThumbnail(image);
            }
        }
    }

    public void RefreshThumbnail(PaintSprite sprite)
    {
        if (_thumbnailImages.TryGetValue(sprite, out var image))
            LoadThumbnail(image, sprite);
    }

    private static void LoadThumbnail(Image image, PaintSprite sprite)
    {
        ClearThumbnail(image);

        try
        {
            if (File.Exists(sprite.ThumbnailPath) &&
                new FileInfo(sprite.ThumbnailPath).Length > 0)
            {
                image.Source = new Bitmap(sprite.ThumbnailPath);
            }
        }
        catch
        {
            image.Source = null;
        }
    }

    private static void ClearThumbnail(Image image)
    {
        if (image.Source is IDisposable bitmap)
            bitmap.Dispose();
        image.Source = null;
    }

    private void SelectSprite(PaintSprite sprite, Border card)
    {
        if (ReferenceEquals(SelectedSprite, sprite))
            return;

        _selectedCard?.Classes.Remove("selected");
        SelectedSprite = sprite;
        _selectedCard = card;
        _selectedCard.Classes.Add("selected");
        SpriteSelected?.Invoke(sprite);
    }

    private void ClearSelection()
    {
        _selectedCard?.Classes.Remove("selected");
        _selectedCard = null;
        SelectedSprite = null;
    }
}
