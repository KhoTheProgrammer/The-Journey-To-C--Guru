double [] arr = {1,4,3,5,2,6,78,9,5,43,2,34};
var stats = GetStats(arr);

Console.WriteLine($"MAX: {stats.Max} MIN: {stats.Min} AVERAGE: {stats.Average}");

(double Max, double Min, double Average) GetStats(double[] arr){
    double max = double.MinValue;
    double min = double.MaxValue;
    double sum = 0;
    double average = 0;

    foreach(double x in arr){
        if (x > max){
            max = x;
        }
        if (x < min){
            min = x;
        }
        sum += x;
    }
    average = sum / arr.Length;

    return (max, min, average);
}