using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp_trc
{
    internal class TCRData
    {

        //型号
        public string Model { get; set; }


        //10个测试值
        public List<double> Values { get; set; }


        //平均值
        public double Average { get; set; }


        //结果
        public string Result { get; set; }

        public string ResultColor { get; set; }


    }
}
