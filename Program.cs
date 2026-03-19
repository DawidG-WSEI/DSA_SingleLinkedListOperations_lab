#nullable disable

TestLinkedListFunctions();

static void RemoveAllDuplicatesFromSortedLinkedList<T>(ref Node<T> head)
    where T : IEquatable<T>, IComparable<T>
{
    if(head == null || head.Next == null)
        return;
  
    var currentValue = head;
    var current = currentValue;
    bool isDuplicate = false;
    T duplicateData = currentValue.Data;
    Node<T> prev = current; 

    while(current != null)
    {
        if(currentValue.Next != null && currentValue.Data.Equals(currentValue.Next.Data))
        {
            currentValue = currentValue.Next;
            isDuplicate = true;
            duplicateData = currentValue.Data;
            if(currentValue.Next == null && isDuplicate == true && duplicateData.Equals(currentValue.Data))
            {
                head = currentValue.Next;
                return;
            }
            continue;
        }

        if(currentValue.Next == null && isDuplicate == true && duplicateData.Equals(currentValue.Data))
        {
            head = currentValue.Next;
            return;
        }

        Node<T> next = current.Next;

        if(next == null)
        {
            if(isDuplicate)
            {
                head = currentValue.Next;
                currentValue = head;
                isDuplicate = false;
                continue;
            }
            currentValue = currentValue.Next;
            current = currentValue;
            prev = current;
            continue;
        }

        if(prev !=null && prev.Data.Equals(next.Data))
        {
            current.Next = next.Next;
            next = current.Next;
            prev = current;
            current = next;
            continue;
        }
        
        if(currentValue.Data.Equals(next.Data))
        {
            current.Next = next.Next;
        }
        prev = current;
        current = next;        
    }
}

static void DistinctElementsInLinkedList<T>(ref Node<T> head)
    where T : IEquatable<T>, IComparable<T>
{
    if(head == null || head.Next == null)
        return;
  
    var currentValue = head;
    var current = currentValue;
    Node<T> prev = current; 

    while(current != null)
    {
        if(currentValue.Next != null && currentValue.Data.Equals(currentValue.Next.Data))
        {
            currentValue = currentValue.Next;
            continue;
        }

        Node<T> next = current.Next;

        if(next == null)
        {
            currentValue = currentValue.Next;
            current = currentValue;
            prev = current;
            continue;
        }

        if(prev !=null && prev.Data.Equals(next.Data))
        {
            current.Next = next.Next;
            next = current.Next;
            prev = current;
            current = next;
            continue;
        }
        
        if(currentValue.Data.Equals(next.Data))
        {
            current.Next = next.Next;
        }
        prev = current;
        current = next;        
    }
}

static Node<T> ReverseSingleLinkedList<T>(Node<T> head)
{
    var current = head;
    Node<T> prev = null;

    while(current != null)
    {   
        Node<T> next = current.Next;
        current.Next = prev;
        prev = current;
        current = next;
    }
    
    return prev;   
}

static void RemoveNodeAt<T>(int position, ref Node<T> head)
{
    if(head == null)
        return;
    
    if(position == 0)
    {        
        head = head.Next; 
        return;
    }

    var current = head;
    for(int i=0; i<position; i++)
    {
        if (current == null)
            return;

        if(i+1 == position && current.Next != null)
        {
            current.Next = current.Next.Next;
            return;
        }
        current = current.Next;
    }        
}

static void MoveLastNodeToFront<T>(ref Node<T> head)
{
    if(head == null || head.Next == null)
        return;
    var nextHead = head;
    var current = head;
    var prev = current;

    do
    {
        if(current.Next == null)
        {
            prev.Next = null;
            current.Next = nextHead;
            head = current;
            return;
        }
        prev = current;
        current = current.Next;
    }
    while(current != null);
}

static Node<T> CreateSingleLinkedList<T>(params T[] arr)
{
    if (arr == null || arr.Length == 0)
        return null;

    Node<T> node = new Node<T>(arr[0]);
    var current = node;

    for (int i = 1; i < arr.Length; i++)
    {
        current.Next = new Node<T>(arr[i]);
        current = current.Next;
    }
    return node;
}

static void AddAtEndOfSingleLinkedList<T>(T element, ref Node<T> head)
{
    if(head == null)
    {
        head = new Node<T>(element);
        return;
    }
    AddAtEndOfSingleLinkedListHelper(element, head);
}

static void AddAtEndOfSingleLinkedListHelper<T>(T element, Node<T> h)
{
    if (h.Next == null)
    {
        h.Next = new Node<T>(element);
        return;
    }
    AddAtEndOfSingleLinkedListHelper(element, h.Next);
}

static void PrintSingleLinkedList<T>(Node<T> head)
{
    Console.Write("head");
    PrintSingleLinkedListHelper(head);
}

static void PrintSingleLinkedListHelper<T>(Node<T> node)
{
    if(node == null)
    {
        Console.Write($" -> null"); 
        return;
    }
    Console.Write($" -> {node.Data}");
    PrintSingleLinkedListHelper(node.Next);
}

#region tests
void TestLinkedListFunctions()
{

    PrintCurrentlyTestedFunctionName(nameof(PrintSingleLinkedList));
    Test1();
    
    PrintCurrentlyTestedFunctionName(nameof(AddAtEndOfSingleLinkedList));
    Test2();
    
    PrintCurrentlyTestedFunctionName(nameof(CreateSingleLinkedList));
    Test3();

    PrintCurrentlyTestedFunctionName(nameof(ReverseSingleLinkedList));
    Test4();

    PrintCurrentlyTestedFunctionName(nameof(MoveLastNodeToFront));
    Test5();

    PrintCurrentlyTestedFunctionName(nameof(RemoveNodeAt));
    Test6();

    PrintCurrentlyTestedFunctionName(nameof(RemoveAllDuplicatesFromSortedLinkedList));
    Test7();

    PrintCurrentlyTestedFunctionName(nameof(DistinctElementsInLinkedList));
    Test8();
    
}

void PrintCurrentlyTestedFunctionName(string name)
{
    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkCyan;
    Console.WriteLine($"###### TESTING FUNCTION NAME --> {{ {name} }} <-- ######");
    Console.ResetColor();
    Console.WriteLine("|");
    Console.Write(" --------->   ");
    
}

void Test1()
{
    Node<int> head1 = 
        new Node<int>(2,
            new Node<int>(5,
                new Node<int>(1)));
    PrintSingleLinkedList<int>(head1);
}

void Test2()
{
    Node<int> head = 
        new Node<int>(2,
            new Node<int>(5,
                new Node<int>(1)));
    AddAtEndOfSingleLinkedList<int>( -1, ref head);
    PrintSingleLinkedList<int>(head);
}

void Test3()
{
    var head = CreateSingleLinkedList<int>(new int[] {1, 2, 3, 4} );
    PrintSingleLinkedList<int>(head);
}

void Test4()
{
    var head = CreateSingleLinkedList<int>(new int[] {1, 2, 3, 4} );
    PrintSingleLinkedList<int>(head);
    PrintSingleLinkedList<int>(ReverseSingleLinkedList<int>(head));
}

void Test5()
{
    var head = CreateSingleLinkedList<int>(new int[] {1, 2, 3, 4} );
    PrintSingleLinkedList<int>(head);
    MoveLastNodeToFront<int>(ref head);
    PrintSingleLinkedList<int>(head);
}

void Test6()
{
    var head = CreateSingleLinkedList<int>(1, 2, 3, 4, 5, 6);
    PrintSingleLinkedList<int>(head);
    RemoveNodeAt<int>(2, ref head);
    PrintSingleLinkedList<int>(head);
}

void Test7()
{
    var head = CreateSingleLinkedList<int>(1, 1, 2, 2, 2, 5, 6);
    PrintSingleLinkedList<int>(head);
    RemoveAllDuplicatesFromSortedLinkedList<int>(ref head);
    PrintSingleLinkedList<int>(head);
}

void Test8()
{
    var head = CreateSingleLinkedList<int>(1, 1, 2, 2, 2, 5, 6);
    PrintSingleLinkedList<int>(head);
    DistinctElementsInLinkedList<int>(ref head);
    PrintSingleLinkedList<int>(head);
}
#endregion
public class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }
    public Node(T data, Node<T> next = null)
    {
        Data = data; Next = next;
    }
    public override string ToString() => (this == null) ? "null" : $"{Data} -> ";
}



