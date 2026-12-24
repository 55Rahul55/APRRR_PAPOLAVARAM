<%@ Page Title="" Language="C#" MasterPageFile="~/Views/APRR_PAPOLAVARAMMaster.Master" AutoEventWireup="true" CodeBehind="UserHome.aspx.cs" 
    Inherits="APRR_PAPOLAVARAM.Views.UserHome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        footer {
            display: none;
        }
        @media(max-width:480px){
            .hm{width:50%;float:left;}
            .hr{width:50%;float:left;}
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="pieData1" runat="server" />
    <section class="contact-box" style="background: #e5e5e5; margin-top: 15px;">
        <div class="container">
            <div class="row">
                <div class="col-xs-12 col-sm-3">
                    <div class="dashboardbox">
                        <div class="innerbox">
                            <div class="row" style="margin: 0px">
                                <div class="col-xs-6 col-sm-6 hm" style="padding: 3px">
                                    <img src="/APRRPACK/assets/images/dashboardimg1.jpg" style="border-radius: 50%; border: 2px solid #fff" />
                                </div>

                                <div class="col-xs-6 col-sm-6 hr" style="padding: 5px">
                                    <p class="dashboardname">No.of Projects</p>
                                    <p class="dashboardvalue">
                                        <asp:Label ID="lbltotalregistrations" class="dashboardvalue" runat="server"></asp:Label>
                                    </p>
                                   
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-xs-12 col-sm-3">
                    <div class="dashboardbox dashboardbox2 dashboardborder2">
                        <div class="innerbox">
                            <div class="row" style="margin: 0px">


                                <div class="col-xs-6 col-sm-6 hm" style="padding: 5px">
                                    <p class="dashboardname">
                                        Approved
                                    </p>
                                    <p class="dashboardvalue">
                                        <asp:Label ID="lblResettlement" class="dashboardvalue" runat="server"></asp:Label></p>

                                </div>

                                <div class="col-xs-6 col-sm-6 hr" style="padding: 3px">
                                    <img src="/APRRPACK/assets/images/dashboardimg3.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right" />
                                    
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-xs-12 col-sm-3">
                    <div class="dashboardbox dashboardborder3">
                        <div class="innerbox">
                            <div class="row" style="margin: 0px">
                                <div class="col-xs-6 col-sm-6 hm" style="padding: 3px">
                                   <%-- <img src="/APRR_PAPOLAVARAM/assets/images/dashboardimg3.jpg" style="border-radius: 50%; border: 2px solid #fff" />--%>
                                    <img src="/APRRPACK/assets/images/dashboardimg2.jpg" style="border-radius: 50%; border: 2px solid #fff;"  />
                                </div>

                                <div class="col-xs-6 col-sm-6 hr" style="padding: 5px">
                                    <p class="dashboardname">No.of Requisitions</p>
                                    <p class="dashboardvalue">
                                        <asp:Label ID="lblApproved" class="dashboardvalue" runat="server"></asp:Label></p>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-xs-12 col-sm-3">
                    <div class="dashboardbox dashboardbox2 dashboardborder4">
                        <div class="innerbox">
                            <div class="row" style="margin: 0px">


                                <div class="col-xs-6 col-sm-6 hm" style="padding: 5px">
                                    <p class="dashboardname"> Preliminary Notifications Generated</p>
                                    <p class="dashboardvalue">
                                        <asp:Label ID="lblRejected" class="dashboardvalue" runat="server"></asp:Label></p>

                                </div>

                                <div class="col-xs-6 col-sm-6 hr" style="padding: 3px">
                                    <img src="/APRRPACK/assets/images/dashboardimg4.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right" />
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-xs-12 col-sm-3">
                    <div class="dashboardbox dashboardbox2 dashboardborder4">
                        <div class="innerbox">
                            <div class="row" style="margin: 0px">


                                <div class="col-xs-6 col-sm-6 hm" style="padding: 5px">
                                    <p class="dashboardname"> Resettlement of Projects</p>
                                    <p class="dashboardvalue">
                                        <asp:Label ID="lblResettlementAprojects" class="dashboardvalue" runat="server">0</asp:Label></p>

                                </div>

                                <div class="col-xs-6 col-sm-6 hr" style="padding: 3px">
                                    <img src="/APRRPACK/assets/images/dashboardimg4.jpg" style="border-radius: 50%; border: 2px solid #fff; float: right" />
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <br />
            <div class="row">
                <div class="col-sm-6">
                    <%--<div id="chartdiv" style="width: 100%; height: 450px; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding-top: 10px"></div>--%>

                    <div id="chart" style="width: 100%; height: 450px; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding-top: 10px"></div>

                </div>
                <div class="col-sm-6">
                    
                    <%--<div id="piechartdiv" style="width: 100%; height: 450px; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding-top: 10px"></div>--%>
                
                <div id="pie_chart2" style="width: 100%; height: 450px; background: #fff; box-shadow: 0px 9px 19px #a39f9f; border-top: 5px solid #384b8f; padding-top: 10px" class="apex-charts" dir="ltr"></div>
                
                </div>
            </div>
          
        </div>
    </section>

    <script src="../assets/assets/libs/apexcharts/apexcharts.min.js"></script>

            <script>
        // pie chart
        var pievalues1 = document.getElementById("<%=pieData1.ClientID%>").value;
        var pisdata1 = pievalues1.split(',').map(Number);
        debugger;

        var options = {
            chart: {
                height: 320,
                type: 'pie',
            },
            //series: pisdata1,//[60, 40],
            series: [30, 20,10,20,20],
            labels: ["No.of Projects", "Approved", "No.of Requisitions", "Preliminary Notifications Generated", "Resettlement of Projects"],
            colors: ["#34c38f", "#074a78", "#074a12", "#074a56", "#074a41"],
            legend: {
                show: true,
                position: 'bottom',
                horizontalAlign: 'left',
                verticalAlign: 'middle',
                floating: false,
                fontSize: '14px',
                offsetX: 0,
            },
            responsive: [{
                breakpoint: 600,
                options: {
                    chart: {
                        height: 240
                    },
                    legend: {
                        show: false
                    },
                }
            }]

        }

        var chart = new ApexCharts(
          document.querySelector("#pie_chart2"),
          options
        );

        chart.render();
    </script>

    <script>
        var options = {
            series: [
            {
                name: "High - 2013",
                data: [28, 29, 33, 36, 32, 32, 33]
            },
            {
                name: "Low - 2013",
                data: [12, 11, 14, 18, 17, 13, 13]
            }
            ],
            chart: {
                height: 350,
                type: 'line',
                dropShadow: {
                    enabled: true,
                    color: '#000',
                    top: 18,
                    left: 7,
                    blur: 10,
                    opacity: 0.2
                },
                toolbar: {
                    show: false
                }
            },
            colors: ['#77B6EA', '#545454'],
            dataLabels: {
                enabled: true,
            },
            stroke: {
                curve: 'smooth'
            },
            title: {
                text: 'Average High & Low Temperature',
                align: 'left'
            },
            grid: {
                borderColor: '#e7e7e7',
                row: {
                    colors: ['#f3f3f3', 'transparent'], // takes an array which will be repeated on columns
                    opacity: 0.5
                },
            },
            markers: {
                size: 1
            },
            xaxis: {
                categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul'],
                title: {
                    text: 'Month'
                }
            },
            yaxis: {
                title: {
                    text: 'Temperature'
                },
                min: 5,
                max: 40
            },
            legend: {
                position: 'top',
                horizontalAlign: 'right',
                floating: true,
                offsetY: -25,
                offsetX: -5
            }
        };

        var chart = new ApexCharts(document.querySelector("#chart"), options);
        chart.render();
    </script>

    <%--<script src="../assets/js/footer.js"></script>--%>
    <script src="https://cdn.amcharts.com/lib/5/index.js"></script>
    <script src="https://cdn.amcharts.com/lib/5/xy.js"></script>
    <script src="https://cdn.amcharts.com/lib/5/percent.js"></script>
    <script src="https://cdn.amcharts.com/lib/5/themes/Animated.js"></script>

    <!--Line Chart code -->
    <script>
am5.ready(function() {

// Create root element
// https://www.amcharts.com/docs/v5/getting-started/#Root_element
var root = am5.Root.new("chartdiv");

// Set themes
// https://www.amcharts.com/docs/v5/concepts/themes/
root.setThemes([
  am5themes_Animated.new(root)
]);

root.dateFormatter.setAll({
  dateFormat: "yyyy",
  dateFields: ["valueX"]
});

var data = [
  {
    date: "2012-01-01",
    value: 8
  },
  {
    date: "2012-01-02",
    value: 10
  },
  {
    date: "2012-01-03",
    value: 12
  },
  {
    date: "2012-01-04",
    value: 14
  },
  {
    date: "2012-01-05",
    value: 11
  },
  {
    date: "2012-01-06",
    value: 6
  },
  {
    date: "2012-01-07",
    value: 7
  },
  {
    date: "2012-01-08",
    value: 9
  },
  {
    date: "2012-01-09",
    value: 13
  },
  {
    date: "2012-01-10",
    value: 15
  },
  {
    date: "2012-01-11",
    value: 19
  },
  {
    date: "2012-01-12",
    value: 21
  },
  {
    date: "2012-01-13",
    value: 22
  },
  {
    date: "2012-01-14",
    value: 20
  },
  {
    date: "2012-01-15",
    value: 18
  },
  {
    date: "2012-01-16",
    value: 14
  },
  {
    date: "2012-01-17",
    value: 16
  },
  {
    date: "2012-01-18",
    value: 18
  },
  {
    date: "2012-01-19",
    value: 17
  },
  {
    date: "2012-01-20",
    value: 15
  },
  {
    date: "2012-01-21",
    value: 12
  },
  {
    date: "2012-01-22",
    value: 10
  },
  {
    date: "2012-01-23",
    value: 8
  }
];

// Create chart
// https://www.amcharts.com/docs/v5/charts/xy-chart/
var chart = root.container.children.push(
  am5xy.XYChart.new(root, {
    focusable: true,
    panX: true,
    panY: true,
    wheelX: "panX",
    wheelY: "zoomX",
  pinchZoomX:true
  })
);

var easing = am5.ease.linear;

// Create axes
// https://www.amcharts.com/docs/v5/charts/xy-chart/axes/
var xAxis = chart.xAxes.push(
  am5xy.DateAxis.new(root, {
    maxDeviation: 0.5,
    groupData: false,
    baseInterval: {
      timeUnit: "day",
      count: 1
    },
    renderer: am5xy.AxisRendererX.new(root, {
      pan:"zoom",
      minGridDistance: 50
    }),
    tooltip: am5.Tooltip.new(root, {})
  })
);

var yAxis = chart.yAxes.push(
  am5xy.ValueAxis.new(root, {
    maxDeviation: 1,
    renderer: am5xy.AxisRendererY.new(root, {pan:"zoom"})
  })
);

// Add series
// https://www.amcharts.com/docs/v5/charts/xy-chart/series/
var series = chart.series.push(
  am5xy.LineSeries.new(root, {
    minBulletDistance: 10,
    xAxis: xAxis,
    yAxis: yAxis,
    valueYField: "value",
    valueXField: "date",
    tooltip: am5.Tooltip.new(root, {
      pointerOrientation: "horizontal",
      labelText: "{valueY}"
    })
  })
);

// Set up data processor to parse string dates
// https://www.amcharts.com/docs/v5/concepts/data/#Pre_processing_data
series.data.processor = am5.DataProcessor.new(root, {
  dateFormat: "yyyy-MM-dd",
  dateFields: ["date"]
});

series.data.setAll(data);

series.bullets.push(function() {
  var circle = am5.Circle.new(root, {
    radius: 4,
    fill: series.get("fill"),
    stroke: root.interfaceColors.get("background"),
    strokeWidth: 2
  });

  return am5.Bullet.new(root, {
    sprite: circle
  });
});

createTrendLine(
  [
    { date: "2012-01-02", value: 10 },
    { date: "2012-01-11", value: 19 }
  ],
  root.interfaceColors.get("positive")
);

createTrendLine(
  [
    { date: "2012-01-17", value: 16 },
    { date: "2012-01-22", value: 10 }
  ],
  root.interfaceColors.get("negative")
);

function createTrendLine(data, color) {
  var series = chart.series.push(
    am5xy.LineSeries.new(root, {
      xAxis: xAxis,
      yAxis: yAxis,
      valueXField: "date",
      stroke: color,
      valueYField: "value"
    })
  );

  series.data.processor = am5.DataProcessor.new(root, {
    dateFormat: "yyyy-MM-dd",
    dateFields: ["date"]
  });

  series.data.setAll(data);
  series.appear(1000, 100);
}

// Add cursor
// https://www.amcharts.com/docs/v5/charts/xy-chart/cursor/
var cursor = chart.set("cursor", am5xy.XYCursor.new(root, {
  xAxis: xAxis
}));
cursor.lineY.set("visible", false);

// add scrollbar
chart.set("scrollbarX", am5.Scrollbar.new(root, {
  orientation: "horizontal"
}));

// Make stuff animate on load
// https://www.amcharts.com/docs/v5/concepts/animations/
series.appear(1000, 100);
chart.appear(1000, 100);

}); // end am5.ready()
</script>



    <!-- Pie Chart code -->
<script>
am5.ready(function() {

// Create root element
// https://www.amcharts.com/docs/v5/getting-started/#Root_element
    var root = am5.Root.new("piechartdiv");

// Set themes
// https://www.amcharts.com/docs/v5/concepts/themes/
root.setThemes([
  am5themes_Animated.new(root)
]);

// Create chart
// https://www.amcharts.com/docs/v5/charts/percent-charts/pie-chart/
var chart = root.container.children.push(
  am5percent.PieChart.new(root, {
    endAngle: 270
  })
);

// Create series
// https://www.amcharts.com/docs/v5/charts/percent-charts/pie-chart/#Series
var series = chart.series.push(
  am5percent.PieSeries.new(root, {
    valueField: "value",
    categoryField: "category",
    endAngle: 270
  })
);

series.states.create("hidden", {
  endAngle: -90
});

// Set data
// https://www.amcharts.com/docs/v5/charts/percent-charts/pie-chart/#Setting_data
series.data.setAll([{
  category: "Lithuania",
  value: 501.9
}, {
  category: "Czechia",
  value: 301.9
}, {
  category: "Ireland",
  value: 201.1
}, {
  category: "Germany",
  value: 165.8
}, {
  category: "Australia",
  value: 139.9
}, {
  category: "Austria",
  value: 128.3
}, {
  category: "UK",
  value: 99
}]);

series.appear(1000, 100);

}); // end am5.ready()
</script>

</asp:Content>
