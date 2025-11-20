using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace FineControls
{
   /// <summary>
   /// Коллекция с поддержкой детальных событий и транзакций для оптимизации UI обновлений.
   /// Основана на List&lt;T&gt; с переопределением всех методов изменения.
   /// </summary>
   public class BatchObservableCollection<T> : List<T>,
       INotifyCollectionChanged,
       INotifyPropertyChanged
   {
      private bool _suppressNotification;

      public event NotifyCollectionChangedEventHandler? CollectionChanged;
      public event PropertyChangedEventHandler? PropertyChanged;

      // === Транзакции ===

      public void BeginUpdate() => _suppressNotification = true;

      public void EndUpdate()
      {
         _suppressNotification = false;
         OnCollectionReset();
      }

      // === Одиночные операции ===

      public new void Add(T item)
      {
         base.Add(item);
         OnCollectionAdd(item, Count - 1);
      }

      public new void Insert(int index, T item)
      {
         base.Insert(index, item);
         OnCollectionAdd(item, index);
      }

      public new bool Remove(T item)
      {
         int index = IndexOf(item);
         if (index >= 0)
         {
            base.RemoveAt(index);
            OnCollectionRemove(item, index);
            return true;
         }
         return false;
      }

      public new void RemoveAt(int index)
      {
         T item = this[index];
         base.RemoveAt(index);
         OnCollectionRemove(item, index);
      }

      public new void Clear()
      {
         base.Clear();
         OnCollectionReset();
      }

      // === Батч-операции ===

      public new void AddRange(IEnumerable<T> collection)
      {
         IList list = collection as IList ?? collection.ToList();
         int startIndex = Count;

         base.AddRange(collection);

         OnCollectionAdd(list, startIndex);
      }

      public new void InsertRange(int index, IEnumerable<T> collection)
      {
         IList list = collection as IList ?? collection.ToList();

         base.InsertRange(index, collection);

         OnCollectionAdd(list, index);
      }

      public void RemoveRange(int index, int count, List<T>? list = null)
      {
         list ??= GetRange(index, count);

         base.RemoveRange(index, count);
         OnCollectionRemove(list, index);
      }
      public new void RemoveRange(int index, int count)
      {
         RemoveRange(index, count, null);
      }

      public new int RemoveAll(Predicate<T> match)
      {
         int result = base.RemoveAll(match);
         if (result > 0)
            OnCollectionReset();
         return result;
      }

      // === Другие операции ===

      public new void Sort()
      {
         base.Sort();
         OnCollectionReset();
      }

      public new void Reverse()
      {
         base.Reverse();
         OnCollectionReset();
      }

      public new T this[int index]
      {
         get => base[index];
         set
         {
            T oldItem = base[index];
            base[index] = value;
            OnCollectionReplace(value, oldItem, index);
         }
      }

      // === Приватные методы уведомлений ===

      private void OnCollectionAdd(object item, int index)
      {
         if (_suppressNotification) return;

         if (item is IList list)
         {
            for (int i = 0; i < list.Count; i++)
               CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
                   NotifyCollectionChangedAction.Add, list[i], index + i));
         }
         else
         {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Add, item, index));
         }

         OnPropertyChanged(nameof(Count));
         OnPropertyChanged("Item[]");
      }

      private void OnCollectionRemove(object item, int index)
      {
         if (_suppressNotification) return;

         if (item is IList list)
         {
            for (int i = 0; i < list.Count; i++)
               CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
                   NotifyCollectionChangedAction.Remove, list[i], index));
         }
         else
         {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
             NotifyCollectionChangedAction.Remove,
             item,
             index));
         }
         OnPropertyChanged(nameof(Count));
         OnPropertyChanged("Item[]");
      }

      private void OnCollectionReplace(T newItem, T oldItem, int index)
      {
         if (_suppressNotification) return;

         CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
             NotifyCollectionChangedAction.Replace,
             newItem,
             oldItem,
             index));

         OnPropertyChanged("Item[]");
      }

      private void OnCollectionReset()
      {
         if (_suppressNotification) return;

         CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(
             NotifyCollectionChangedAction.Reset));

         OnPropertyChanged(nameof(Count));
         OnPropertyChanged("Item[]");
      }

      private void OnPropertyChanged(string propertyName)
      {
         PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
      }
   }
}