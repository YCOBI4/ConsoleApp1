using namespace std;
//Инициализация переменных
double x, n, am;
int sum;

int main()

{
    setlocale(LC_ALL, "Rus");

    cout << "Введите значение x: ";
    cin >> x;
    cout << "Введите количество элементов ряда ";
    cin >> n;
   //Вычисление
    for (int i = 1; i <= n; i++)
    {
        am = i * pow(-x, (i - 1));
        sum += am;
    }
    cout << "Сумма ряда Тейлора:" << endl;
    cout << sum << endl;
}
//Скольку тут коммитов?