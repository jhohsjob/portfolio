using System.Collections.Generic;
using System.Threading.Tasks;


/// <summary>
/// id를 가진 PVO 목록 저장소의 공통 로직.
/// 파생 클래스는 id 추출과 기본 데이터 생성만 구현한다.
/// </summary>
public abstract class JsonListStorage<T> where T : class
{
    private readonly JsonFileStorage<List<T>> _file;
    private List<T> _items = new();

    protected IReadOnlyList<T> items => _items;

    protected JsonListStorage(string fileName)
    {
        _file = new JsonFileStorage<List<T>>(fileName);
    }

    protected abstract int GetId(T item);
    protected abstract List<T> CreateDefault();

    public T GetById(int id)
    {
        foreach (var item in _items)
        {
            if (GetId(item) == id)
            {
                return item;
            }
        }

        return null;
    }

    public async Task LoadAsync()
    {
        if (_file.Exists())
        {
            _items = _file.Load();

            if (AddMissingItems())
            {
                await SaveAsync();
            }
        }
        else
        {
            _items = CreateDefault();
            await SaveAsync();
        }
    }

    public Task SaveAsync() => _file.SaveAsync(_items);

    public async Task UpdateAsync(T changeData)
    {
        int id = GetId(changeData);
        int index = _items.FindIndex(x => GetId(x) == id);
        if (index < 0)
        {
            return;
        }

        _items[index] = changeData;

        await SaveAsync();
    }

    // 저장 파일이 만들어진 뒤에 추가된 정의를 기본값으로 채운다
    private bool AddMissingItems()
    {
        bool added = false;

        foreach (var item in CreateDefault())
        {
            if (GetById(GetId(item)) == null)
            {
                _items.Add(item);
                added = true;
            }
        }

        return added;
    }
}
