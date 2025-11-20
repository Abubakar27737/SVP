
$(document).ready(function () {
    var FXWavyGraphData1 = [];
    var FXWavyGraphData2 = [];
    var months = [];
    $.ajax({
        type: "GET",
        url: "/FXRequest/Dashboard?handler=WavyChart",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            //console.log(response);
            FXWavyGraphData1 = response.ac;
            FXWavyGraphData2 = response.rc;
            months = response.rm;
            //alert(WavyGraphData1[0]);
            var fxctx1 = document.getElementById("fxchart1").getContext("2d");
            var fxdata1 = {
                labels: months,
                datasets: [
                    {
                        label: "My First dataset",
                        fillColor: "rgba(220,220,220,0.2)",
                        strokeColor: "rgba(220,220,220,1)",
                        pointColor: "rgba(220,220,220,1)",
                        pointStrokeColor: "#fff",
                        pointHighlightFill: "#fff",
                        pointHighlightStroke: "rgba(220,220,220,1)",
                        data: FXWavyGraphData1
                    },
                    {
                        label: "My Second dataset",
                        fillColor: "rgba(34,186,160,0.2)",
                        strokeColor: "rgba(34,186,160,1)",
                        pointColor: "rgba(34,186,160,1)",
                        pointStrokeColor: "#fff",
                        pointHighlightFill: "#fff",
                        pointHighlightStroke: "rgba(18,175,203,1)",
                        data: FXWavyGraphData2
                    }
                ]
            };
            var fxchart1 = new Chart(fxctx1).Line(fxdata1, {
                scaleShowGridLines: true,
                scaleGridLineColor: "rgba(0,0,0,.05)",
                scaleGridLineWidth: 1,
                scaleShowHorizontalLines: true,
                scaleShowVerticalLines: true,
                bezierCurve: true,
                bezierCurveTension: 0.4,
                pointDot: true,
                pointDotRadius: 4,
                pointDotStrokeWidth: 1,
                pointHitDetectionRadius: 20,
                datasetStroke: true,
                datasetStrokeWidth: 2,
                datasetFill: true,
                legendTemplate: "<ul class=\"<%=name.toLowerCase()%>-legend\"><% for (var i=0; i<datasets.length; i++){%><li><span style=\"background-color:<%=datasets[i].strokeColor%>\"></span><%if(datasets[i].label){%><%=datasets[i].label%><%}%></li><%}%></ul>",
                responsive: true
            });
        },
        error: function (response) {
            alert(response + " error");
        },
        failure: function (response) {
            alert(response + " failed");
        }
    });
});
