using MH.Utils.Collections;
using MH.Utils.Tree;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace MH.Utils.BaseClasses;

public class MenuItem : TreeItem {
  private CompositeObservableCollection<ITreeItem>? _composite;

  public ICommand? Command { get; }
  public object? CommandParameter { get; set; }
  public string? InputGestureText { get; set; }
  public new string Icon => !string.IsNullOrEmpty(base.Icon) ? base.Icon : (Command as RelayCommandBase)?.Icon ?? string.Empty;
  public string Text => !string.IsNullOrEmpty(Name) ? Name : (Command as RelayCommandBase)?.Text ?? string.Empty;

  public MenuItem(string? icon, string name) : base(icon, name) { }

  public MenuItem(string? icon, string name, IEnumerable<ITreeItem> items) : this(icon, name) {
    foreach (var item in items) Add(item);
  }

  public MenuItem(ICommand command, object? commandParameter = null, string? icon = null) {
    if (!string.IsNullOrEmpty(icon)) base.Icon = icon;
    Command = command;
    CommandParameter = commandParameter;

    if (command is RelayCommandBase rc)
      rc.Bind(nameof(RelayCommandBase.Text), x => x.Text, x => OnPropertyChanged(nameof(Text)), false);
  }

  public void Add(ITreeItem menuItem) {
    Items.Add(menuItem);
  }

  public MenuItem AddSource(ITreeItem item) {
    _composite ??= new(Items);
    _composite.Add(item);
    return this;
  }

  public MenuItem AddSource<T>(IList<T> collection, ICommand command) {
    _composite ??= new(Items);
    _composite.AddCollection(collection, item => _wrapItem<T>(item, command));
    return this;
  }

  private MenuItem _wrapItem<T>(T item, ICommand command) =>
    new MenuItem(command) {
      Data = item,
      CommandParameter = item
    };

  public MenuItem? GetWithData(object? data) =>
    data == null ? null : Items.SingleOrDefault(x => ReferenceEquals(x.Data, data)) as MenuItem;

  public void RemoveWithData(object? data) {
    if ((GetWithData(data) is not { } menuItem)) return;
    Items.Remove(menuItem);
  }

  public void ReplaceWithData(object? data, MenuItem newMenuItem) {
    if ((GetWithData(data) is not { } menuItem)) return;
    var idx = Items.IndexOf(menuItem);
    Items.RemoveAt(idx);
    Items.Insert(idx, newMenuItem);
  }
}