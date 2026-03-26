#include <bits/stdc++.h>
using namespace std;
class LFUCache
{

public:
    class Node
    {
    public:
        int key, value, count;
        Node *next, *prev;

        Node(int key, int value)
        {
            this->key = key;
            this->value = value;
            this->count = 1;
            this->next = nullptr;
            this->prev = nullptr;
        }
    };

    int capacity;
    unordered_map<int, Node *> keyNodeMap;
    unordered_map<int, list<Node *>> freqNodeListMap;
    int minFreq;
    LFUCache(int capacity)
    {
        this->capacity = capacity;
        this->minFreq = 1; // required to track the minimum frequency for keys of the cache
    }
    ~LFUCache()
    {
        for (auto &pair : keyNodeMap)
        {
            delete pair.second;
        }
    }
    int get(int key)
    {
        if (keyNodeMap.find(key) == keyNodeMap.end())
        {
            return -1;
        }
        Node *node = keyNodeMap[key];
        int value = node->value;
        int freq = node->count;
        freqNodeListMap[freq].remove(node);
        if (freqNodeListMap[freq].empty())
        {
            if (minFreq == freq) // If the minimum frequency is the same as the current frequency, we need to update it
            {
                minFreq++;
            }
            freqNodeListMap.erase(freq);
        }
        node->count++;
        freqNodeListMap[node->count].push_back(node);
        return value;
    }
    void updateValueAndFrequency(int key, int value)
    {
        // afdter updating, we are thinkiung it is now a new entry
        // write case so it is freqnt data and we want to keep it in the cache
        Node *node = keyNodeMap[key];
        node->value = value;
        int freq = node->count;
        freqNodeListMap[freq].remove(node);
        if (freqNodeListMap[freq].empty())
        {
            freqNodeListMap.erase(freq);
        }
        node->count++;
        freqNodeListMap[node->count].push_back(node);
    }
    void put(int key, int value)
    {
        if (keyNodeMap.find(key) != keyNodeMap.end())
        {
            updateValueAndFrequency(key, value); // Update frequency with zero
            return;
        }
        else // check if the cache is full, if it is full, we need to remove the least frequently used key
        {
            if (keyNodeMap.size() >= capacity)
            {
                Node *nodeToRemove = freqNodeListMap[minFreq].front();
                freqNodeListMap[minFreq].pop_front();
                if (freqNodeListMap[minFreq].empty())
                {
                    freqNodeListMap.erase(minFreq);
                    // how to update minFreq after removing the least frequently used key?
                    minFreq = 1; // as new entry will be added with frequency 1, so we can set minFreq to 1
                }
                keyNodeMap.erase(nodeToRemove->key);
            }
            keyNodeMap[key] = new Node(key, value);
            freqNodeListMap[1].push_back(keyNodeMap[key]);
             minFreq = 1; // reset minFreq to 1 for the new entry
        }
    }
};
int main()
{
#ifndef ONLINE_JUDGE
    freopen("../input.txt", "r", stdin);
    freopen("../output.txt", "w", stdout);
#endif
    ios_base::sync_with_stdio(0);
    cin.tie(0);
    cout.tie(0);

    // ===== TEST 1: Basic Put and Get =====
    cout << "TEST 1: Basic Put and Get" << endl;
    LFUCache lfu1(2);
    lfu1.put(1, 1);
    lfu1.put(2, 2);
    cout << "get(1): " << lfu1.get(1) << " (expected: 1)" << endl;
    cout << "get(2): " << lfu1.get(2) << " (expected: 2)" << endl;
    cout << endl;

    // ===== TEST 2: Eviction on Capacity Overflow =====
    cout << "TEST 2: Eviction when capacity exceeded" << endl;
    LFUCache lfu2(2);
    lfu2.put(1, 1);
    lfu2.put(2, 2);
    cout << "get(1): " << lfu2.get(1) << " (expected: 1)" << endl; // freq[1] = 2
    lfu2.put(3, 3);                                                // evicts key 2 (freq = 1, least frequently used)
    cout << "get(2): " << lfu2.get(2) << " (expected: -1)" << endl;
    cout << "get(3): " << lfu2.get(3) << " (expected: 3)" << endl;
    cout << endl;

    // ===== TEST 3: Same Frequency - LRU Tiebreaker =====
    cout << "TEST 3: Same frequency, evict oldest (LRU order)+++++++++++++++" << endl;
    LFUCache lfu3(2);
    lfu3.put(1, 1); // t=0, freq=1
    lfu3.put(2, 2); // t=1, freq=1
    // Both have freq=1, when we add 3rd, key 1 should be evicted (older)
    lfu3.put(3, 3); // evicts key 1
    cout << "get(1): " << lfu3.get(1) << " (expected: -1)" << endl;
    cout << "get(2): " << lfu3.get(2) << " (expected: 2)" << endl;
    cout << "get(3): " << lfu3.get(3) << " (expected: 3)" << endl;
    cout << endl;

    // ===== TEST 4: Update Existing Key =====
    cout << "TEST 4: Update existing key" << endl;
    LFUCache lfu4(2);
    lfu4.put(1, 1);
    lfu4.put(2, 2);
    lfu4.put(1, 10); // update key 1, freq increases
    cout << "get(1): " << lfu4.get(1) << " (expected: 10)" << endl;
    lfu4.put(3, 3); // evicts key 2 (freq=1), not key 1 (freq=2)
    cout << "get(2): " << lfu4.get(2) << " (expected: -1)" << endl;
    cout << "get(1): " << lfu4.get(1) << " (expected: 10)" << endl;
    cout << endl;

    // ===== TEST 5: Multiple Accesses =====
    cout << "TEST 5: Multiple accesses on same key" << endl;
    LFUCache lfu5(3);
    lfu5.put(1, 1);                            // freq=1
    lfu5.put(2, 2);                            // freq=1
    lfu5.put(3, 3);                            // freq=1
    cout << "get(1): " << lfu5.get(1) << endl; // freq[1] = 2
    cout << "get(1): " << lfu5.get(1) << endl; // freq[1] = 3
    cout << "get(2): " << lfu5.get(2) << endl; // freq[2] = 2
    lfu5.put(4, 4);                            // evicts key 3 (freq=1)
    cout << "get(3): " << lfu5.get(3) << " (expected: -1)" << endl;
    cout << "get(4): " << lfu5.get(4) << " (expected: 4)" << endl;
    cout << endl;

    // ===== TEST 6: Non-existent Key =====
    cout << "TEST 6: Access non-existent key" << endl;
    LFUCache lfu6(2);
    lfu6.put(1, 1);
    cout << "get(5): " << lfu6.get(5) << " (expected: -1)" << endl;
    cout << endl;

    // ===== TEST 7: Capacity 1 =====
    cout << "TEST 7: Capacity 1" << endl;
    LFUCache lfu7(1);
    lfu7.put(1, 1);
    lfu7.put(2, 2); // evicts key 1
    cout << "get(1): " << lfu7.get(1) << " (expected: -1)" << endl;
    cout << "get(2): " << lfu7.get(2) << " (expected: 2)" << endl;
    cout << endl;

    return 0;
}