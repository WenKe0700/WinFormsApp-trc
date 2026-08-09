namespace WinFormsApp_trc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            //1. 获取型号

            string model = txtModel.Text;



            //2. 获取输入的TCR字符串

            string input = txtValues.Text;



            /*
              例如：

              输入：

              1.2,2.3,1.5


              split之后：

              ["1.2","2.3","1.5"]

            */


            string[] array = input.Split(',');



            //保存TCR数据

            List<double> values = new List<double>();



            foreach (string item in array)
            {

                //字符串转换成double

                double value = double.Parse(item);


                values.Add(value);

            }



            //3.计算平均值

            double avg = values.Average();



            //4.判断

            string result;


            if (Math.Abs(avg) <= 3.5)
            {

                result = "合格";

            }
            else
            {

                result = "不合格";

            }



            //5.创建对象保存数据

            TCRData data = new TCRData();


            data.Model = model;

            data.Values = values;

            data.Average = avg;

            data.Result = result;



            //6.显示结果


            lblResult.Text =
                $"型号:{data.Model}\r\n" +
                $"平均TCR:{data.Average:F2}\r\n" +
                $"结果:{data.Result}";


        }


    }
}
