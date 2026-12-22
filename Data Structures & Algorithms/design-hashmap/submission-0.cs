public class MyHashMap {
    Dictionary<int,int> map = new Dictionary<int,int>();
    public MyHashMap() {
        
    }
    
    public void Put(int key, int value) {
        map[key] = value;
    }
    
    public int Get(int key) {
        int value = -1;
        if(map.ContainsKey(key)){
            value = map[key];
        }
        return value;
    }
    
    public void Remove(int key) {
        map.Remove(key);
    }
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */