using System.Diagnostics;

bool done = true;
List<int> list = new List<int>();

while(done){

    Console.WriteLine("Enter a number (0 to stop): ");
    int num = Convert.ToInt32(Console.ReadLine());

    if (num != 0){
        list.Add(num);
    }
    else{
        done = false;
    }
}

Console.WriteLine("Listenin sırasız hali: " + string.Join(", ", list));

bool swapped;

do {
    swapped = false;
    for (int i = 0; i < list.Count - 1; i++){
        if (list[i] > list[i+1]){
            int tmp = list[i];
            list[i] = list[i+1];
            list[i+1] = tmp;
            swapped = true;
        }
    }
}
while(swapped);

Console.WriteLine("Listenin sıralı hali: " + string.Join(", ", list));