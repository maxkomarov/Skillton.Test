using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Skillton.Test.ConsoleNavigator
{
    public class NavigatorNodeCollection<TKey, TValue> : IDictionary<int, INavigatorNode>
    {
        private readonly SortedDictionary<int, INavigatorNode> _nodeCollection 
            = new SortedDictionary<int, INavigatorNode>();

        public IOrderedEnumerable<KeyValuePair<int, INavigatorNode>> Sort()
        {
            return _nodeCollection.ToArray().OrderBy(node => node.Key);
        }

        public void AddRange(IEnumerable<KeyValuePair<int, INavigatorNode>> nodes)
        {
            foreach (var node in nodes)
                _nodeCollection.Add(node.Key, node.Value);
        }

        #region IDictionary<TKey, TValue> имплементация

        public ICollection<int> Keys => _nodeCollection.Keys;

        public ICollection<INavigatorNode> Values => _nodeCollection.Values;

        public bool IsReadOnly => false;

        public int Count => _nodeCollection.Count;

        public INavigatorNode this[int key] { get => _nodeCollection[key]; set => _nodeCollection[key] = value; }

        public SortedDictionary<int, INavigatorNode>.Enumerator GetEnumerator() => _nodeCollection.GetEnumerator();

        public bool ContainsKey(int key) => _nodeCollection.ContainsKey(key);

        public void Add(int key, INavigatorNode value) => _nodeCollection.Add(key, value);

        public bool Remove(int key) => _nodeCollection.Remove(key);

        public bool TryGetValue(int key, out INavigatorNode value) => _nodeCollection.TryGetValue(key, out value);

        public void Add(KeyValuePair<int, INavigatorNode> item) => _nodeCollection.Add(item.Key, item.Value);

        public void Clear() => _nodeCollection.Clear();

        public bool Contains(KeyValuePair<int, INavigatorNode> item) => _nodeCollection.Contains(item);

        public void CopyTo(KeyValuePair<int, INavigatorNode>[] array, int arrayIndex) => _nodeCollection.CopyTo(array, arrayIndex);

        public bool Remove(KeyValuePair<int, INavigatorNode> item) => _nodeCollection.Remove(item.Key);

        IEnumerator<KeyValuePair<int, INavigatorNode>> 
            IEnumerable<KeyValuePair<int, INavigatorNode>>.GetEnumerator() => _nodeCollection.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _nodeCollection.GetEnumerator();

        #endregion
    }
}
