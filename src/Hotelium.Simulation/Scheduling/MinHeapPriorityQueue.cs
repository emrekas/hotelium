using System;
using System.Collections.Generic;

namespace Hotelium.Simulation.Scheduling
{
    /// <summary>
    /// Deterministic binary min-heap priority queue with strict sequence-number FIFO tie-breaking.
    /// Replaces System.Collections.Generic.PriorityQueue on netstandard2.1.
    /// </summary>
    public sealed class MinHeapPriorityQueue<T>
    {
        private readonly struct HeapNode
        {
            public readonly T Item;
            public readonly long SequenceId;

            public HeapNode(T item, long sequenceId)
            {
                Item = item;
                SequenceId = sequenceId;
            }
        }

        private readonly IComparer<T> _comparer;
        private readonly List<HeapNode> _heap = new List<HeapNode>();
        private long _nextSequenceId;

        public int Count => _heap.Count;
        public long NextSequenceId => _nextSequenceId;

        public MinHeapPriorityQueue(IComparer<T>? comparer = null, long initialSequenceId = 1)
        {
            _comparer = comparer ?? Comparer<T>.Default;
            _nextSequenceId = initialSequenceId < 1 ? 1 : initialSequenceId;
        }

        public long Enqueue(T item)
        {
            long seq = _nextSequenceId++;
            InsertNode(new HeapNode(item, seq));
            return seq;
        }

        /// <summary>
        /// Enqueues with an explicit sequence number (used when restoring serialized queues).
        /// Advances <see cref="NextSequenceId"/> past <paramref name="explicitSequenceId"/> if needed.
        /// </summary>
        public void EnqueueWithSequence(T item, long explicitSequenceId)
        {
            if (explicitSequenceId >= _nextSequenceId)
            {
                _nextSequenceId = checked(explicitSequenceId + 1);
            }

            InsertNode(new HeapNode(item, explicitSequenceId));
        }

        public T Peek()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("Priority queue is empty.");
            }

            return _heap[0].Item;
        }

        public bool TryPeek(out T item)
        {
            if (_heap.Count == 0)
            {
                item = default!;
                return false;
            }

            item = _heap[0].Item;
            return true;
        }

        public T Dequeue()
        {
            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("Priority queue is empty.");
            }

            T result = _heap[0].Item;
            int lastIndex = _heap.Count - 1;
            HeapNode last = _heap[lastIndex];
            _heap.RemoveAt(lastIndex);

            if (_heap.Count > 0)
            {
                _heap[0] = last;
                SiftDown(0);
            }

            return result;
        }

        public bool TryDequeue(out T item)
        {
            if (_heap.Count == 0)
            {
                item = default!;
                return false;
            }

            item = Dequeue();
            return true;
        }

        public void Clear(long resetSequenceId = 1)
        {
            _heap.Clear();
            _nextSequenceId = resetSequenceId < 1 ? 1 : resetSequenceId;
        }

        public void SetNextSequenceId(long nextSequenceId)
        {
            _nextSequenceId = nextSequenceId < 1 ? 1 : nextSequenceId;
        }

        /// <summary>
        /// Returns all items in strict deterministic dequeue order without mutating the queue.
        /// </summary>
        public List<T> ToOrderedList()
        {
            if (_heap.Count == 0)
            {
                return new List<T>();
            }

            var nodes = new List<HeapNode>(_heap);
            nodes.Sort(CompareNodes);

            var result = new List<T>(nodes.Count);
            for (int i = 0; i < nodes.Count; i++)
            {
                result.Add(nodes[i].Item);
            }

            return result;
        }

        private void InsertNode(HeapNode node)
        {
            _heap.Add(node);
            SiftUp(_heap.Count - 1);
        }

        private void SiftUp(int index)
        {
            HeapNode item = _heap[index];
            while (index > 0)
            {
                int parent = (index - 1) >> 1;
                if (CompareNodes(item, _heap[parent]) >= 0)
                {
                    break;
                }

                _heap[index] = _heap[parent];
                index = parent;
            }

            _heap[index] = item;
        }

        private void SiftDown(int index)
        {
            int count = _heap.Count;
            HeapNode item = _heap[index];

            while (true)
            {
                int left = (index << 1) + 1;
                if (left >= count)
                {
                    break;
                }

                int smallest = left;
                int right = left + 1;
                if (right < count && CompareNodes(_heap[right], _heap[left]) < 0)
                {
                    smallest = right;
                }

                if (CompareNodes(item, _heap[smallest]) <= 0)
                {
                    break;
                }

                _heap[index] = _heap[smallest];
                index = smallest;
            }

            _heap[index] = item;
        }

        private int CompareNodes(HeapNode left, HeapNode right)
        {
            int cmp = _comparer.Compare(left.Item, right.Item);
            return cmp != 0 ? cmp : left.SequenceId.CompareTo(right.SequenceId);
        }
    }
}
