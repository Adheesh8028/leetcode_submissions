public class MyHashSet {
     HashSet<int>  hashSet= new HashSet<int>();
    public MyHashSet() {

    }
    
    public void Add(int key) {
        hashSet.Add(key);
    }
    
    public void Remove(int key) {
        hashSet.Remove(key);
    }
    
    public bool Contains(int key) {
        if(hashSet.Contains(key)){
            return true;
        }
        return false;
        
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */