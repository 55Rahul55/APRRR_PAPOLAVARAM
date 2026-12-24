
<%--<script type="text/javascript">
    $(function () {

        $('input[name="filetype"]').change(function () {
            Emptyexceptradio();
        })
        $("#ddlsize").change(function () {
            Emptyexceptsize();
        })
        $('input[name="many"]').change(function () {
            Emptyexceptmany();
        })
        $("#uploadfile").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var ddlsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select file type");
                return false;
            }
            else if (ddlsize.val() == "00") {
                alert("Please select file size");
                ddlsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple file");
                return false;
            }
            else {


            }
        });
        $("#uploadfile").change(function (e) {
            var filetype = $('input[name="filetype"]:checked').val();
            var fileallow = $('input[name="many"]:checked').val();

            if (fileallow == "single" && (filetype == "jpg" || filetype == "jpeg" || filetype == "png")) {
                var fileTypes = ['jpg', 'jpeg', 'png'];
                //$("input:file").change(function (evt) {
                var parentEl = $(this).parent();
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;

                // alert(nofiles);
                //acceptable file types

                // if (nofiles == "single") {
                // FileReader support
                if (FileReader && files && files.length) {
                    var fr = new FileReader();
                    var extension = files[0].name.split('.').pop().toLowerCase();
                    fr.onload = function (e) {
                        success = fileTypes.indexOf(extension) > -1;
                        if (success)
                            $("#preview").show();
                        $("#preview").append('<img src="' + fr.result + '" class="preview"/>');
                    }
                    fr.onloadend = function (e) {
                        console.debug("Load End");
                    }
                    fr.readAsDataURL(files[0]);
                }

                ValidateUploadFiles();
                ClearCanvas();

                // });
            }
            else if (fileallow == "single" && filetype == "pdf") {
                var pdfjsLib = window['pdfjs-dist/build/pdf'];
                // The workerSrc property shall be specified.
                pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
                // if (nofiles == "single") {
                //  $("input:file").change(function (e) {
                var file = e.target.files[0]
                if (file.type == "application/pdf") {
                    $("#previewpdf").show();
                    var fileReader = new FileReader();
                    fileReader.onload = function () {
                        var pdfData = new Uint8Array(this.result);
                        // Using DocumentInitParameters object to load binary data.
                        var loadingTask = pdfjsLib.getDocument({ data: pdfData });
                        loadingTask.promise.then(function (pdf) {
                            console.log('PDF loaded');

                            // Fetch the first page
                            var pageNumber = 1;
                            pdf.getPage(pageNumber).then(function (page) {
                                console.log('Page loaded');

                                var scale = 1.5;
                                var viewport = page.getViewport({ scale: scale });

                                // Prepare canvas using PDF page dimensions
                                var canvas = $("#pdfViewer")[0];
                                var context = canvas.getContext('2d');
                                canvas.height = viewport.height;
                                canvas.width = viewport.width;

                                // Render PDF page into canvas context
                                var renderContext = {
                                    canvasContext: context,
                                    viewport: viewport
                                };
                                var renderTask = page.render(renderContext);
                                renderTask.promise.then(function () {
                                    console.log('Page rendered');
                                });

                            });
                        }, function (reason) {
                            // PDF loading error
                            console.error(reason);
                        });
                    };
                    fileReader.readAsArrayBuffer(file);
                    ValidateUploadFiles();
                    ClearCanvas();
                }
                else {

                }
                // });
            }
            else {
                ValidateUploadFiles();
            }
        });

        $("#btnupload").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var ddlsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select file type");
                return false;
            }
            else if (ddlsize.val() == "00") {
                alert("Please select file size");
                ddlsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple file");
                return false;
            }
            else if (fileupload.val() == "" || null || undefined) {
                alert("Please choose files to upload");
                fileupload.focus();
                return false;
            }
            else {
                //Savefiles();
                $("#loader").show().delay(2500).queue(function (n) {
                    //alert("successfully uploaded"); $(this).hide(); n();
                })



            }

        })


    })

var ValidateUploadFiles = () => {
    var nofiles = $('input[name="many"]:checked').val();
    var filetype = $('input[name="filetype"]:checked').val();
    //if (nooffiles == "single" && typeofile == "jpg" || "jpeg" || "png") {
    //}
    var files = $("#uploadfile");
    var size = $("#dropsize").val();
    if (files.val() != '') {
        var count_of = files.get(0).files.length;
        if (nofiles == "single" && count_of > 1) {
            alert("Please select only 1 file");
            filevalclear();
            // $("#uploadfile").val("");
            return false;
        }
        else {
            for (var i = 0; i < files.get(0).files.length; ++i) {

                var filename = files.get(0).files[i].name;
                var sizeinbytes = files.get(0).files[i].size;
                var filesize = (sizeinbytes / (1024 * 1024)).toFixed(2);
                //alert(filesize);
                var extension = filename.split('.').pop().toLowerCase();
                //var regex = /^([A-Za-z0-9_])+(.pdf|.jpeg|.jpg|.png|.doc|.docx|.xlsx|.xls)$/;
                var regex = /^[A-Za-z0-9. ]+$/;
                var f = $("#uploadfile").val();
                // var regexn = /^([A-Za-z0-9_])+(.)((pdf)|(jpg)|(jpeg)|(png)|(doc)|(docx)|(xls)|(xlsx))$/;
                var regexn = /^([A-Za-z0-9_ ])+(.)((pdf)|(jpg)|(jpeg)|(png)|(doc)|(docx)|(xls)|(xlsx))$/;
                if ((!regex.test(filename))) {
                    alert("File name shouldn't have special characters");
                    filevalclear();
                    return false;
                }
                if (!regexn.test(filename)) {
                    //alert("1.FileName shouldn't Contain special characters \n 2.FileName Don't allow  Two Dots");
                    alert("File Format Allowed Types Only i.e," + filetype);
                    filevalclear();
                    ClearCanvas();
                    return false;
                }

                if (Math.fround(filesize) <= Math.fround(size)) {
                    if (filetype.indexOf(extension) == -1) {
                        alert("Please Upload selected file type only i.e," + filetype);
                        $("#preview").hide();
                        $("#previewpdf").hide();
                        filevalclear();
                        return false;
                    }

                }
                       
                else {
                    alert("File size shouldn't be greater than selected size");
                    filevalclear();
                    ClearCanvas();
                    return false;
                }
            }
        }

    }
    else {
        alert("Please upload a file");
        filevalclear();
        return false;
    }
}

//$(function () {
//    //  $('input[name="many"]:checked').val();
//    // $("select").select2();
//    let nooffiles = $('input[name="many"]:checked').val();
//    let typeofile = $('input[name="filetype"]:checked').val();
//    //if (nooffiles == "single" && typeofile == "jpg" || "jpeg" || "png") {
//    var fileTypes = ['jpg', 'jpeg', 'png'];
//    $("input:file").change(function (evt) {
//        var parentEl = $(this).parent();
//        var tgt = evt.target || window.event.srcElement,
//            files = tgt.files;

//        // alert(nofiles);
//        //acceptable file types

//        // if (nofiles == "single") {
//        // FileReader support
//        if (FileReader && files && files.length) {
//            var fr = new FileReader();
//            var extension = files[0].name.split('.').pop().toLowerCase();
//            fr.onload = function (e) {
//                success = fileTypes.indexOf(extension) > -1;
//                if (success)
//                    $("#preview").show();
//                $("#preview").append('<img src="' + fr.result + '" class="preview"/>');
//            }
//            fr.onloadend = function (e) {
//                console.debug("Load End");
//            }
//            fr.readAsDataURL(files[0]);
//        }



//    });


//    var pdfjsLib = window['pdfjs-dist/build/pdf'];
//    // The workerSrc property shall be specified.
//    pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
//    // if (nofiles == "single") {
//    $("input:file").change(function (e) {
//        var file = e.target.files[0]
//        if (file.type == "application/pdf") {
//            $("#previewpdf").show();
//            var fileReader = new FileReader();
//            fileReader.onload = function () {
//                var pdfData = new Uint8Array(this.result);
//                // Using DocumentInitParameters object to load binary data.
//                var loadingTask = pdfjsLib.getDocument({ data: pdfData });
//                loadingTask.promise.then(function (pdf) {
//                    console.log('PDF loaded');

//                    // Fetch the first page
//                    var pageNumber = 1;
//                    pdf.getPage(pageNumber).then(function (page) {
//                        console.log('Page loaded');

//                        var scale = 1.5;
//                        var viewport = page.getViewport({ scale: scale });

//                        // Prepare canvas using PDF page dimensions
//                        var canvas = $("#pdfViewer")[0];
//                        var context = canvas.getContext('2d');
//                        canvas.height = viewport.height;
//                        canvas.width = viewport.width;

//                        // Render PDF page into canvas context
//                        var renderContext = {
//                            canvasContext: context,
//                            viewport: viewport
//                        };
//                        var renderTask = page.render(renderContext);
//                        renderTask.promise.then(function () {
//                            console.log('Page rendered');
//                        });
//                    });
//                }, function (reason) {
//                    // PDF loading error
//                    console.error(reason);
//                });
//            };
//            fileReader.readAsArrayBuffer(file);
//        }
//        else {

//        }
//    });



//})
$("#btndiscard").click(function () {
    Empty();
})
var Emptyexceptradio = function () {
    $('#uploadfile').val("");
    // $('input[name="filetype"]').prop("checked", false);
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    ClearCanvas();
}
var Emptyexceptsize = function () {
    $('#uploadfile').val("");
    // $('input[name="filetype"]').prop("checked", false);
    $('input[name="many"]').prop("checked", false);
    ClearCanvas();
    // $("#ddlsize").val("00");
}
var Emptyexceptmany = function () {
    $('#uploadfile').val("");
    ClearCanvas();
    // $('input[name="filetype"]').prop("checked", false);
    //  $('input[name="many"]').prop("checked", false);
    //$("#ddlsize").val("00");
}
var Empty = function () {

    $('#uploadfile').val("");
    $('input[name="filetype"]').prop("checked", false); 
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    ClearCanvas();
}
var ClearCanvas = () => {
        
    $("#previewpdf").hide();
    $("#preview").hide();
       
}

var filevalclear = () => {
    $("#uploadfile").val("");
    ClearCanvas();
}
var Savefiles = () => {//fun start
    var Result = Ajaxfunctioncall_Withoutparams("FileUpload.aspx", "FileUploadSave");
}
function Ajaxfunctioncall_Withoutparams(pagename, methodname) {
    var retresponse = '';
    var urlmethod = "/" + methodname; //  '/SaveValues'; 
    //ajax fun start

    $.ajax({
        type: "POST",
        url: pagename + urlmethod, // '/SaveEvent',
        data: {},
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        beforeSend: function () {

            $("#loader").show();
            //  Checklogoutsession();
        },
        success: function (data) {
            //    debugger;
            var msg = data.d;
            // alert('Your Request Successfully'); 
            retresponse = data;
            if (retresponse != '[]') {
                if (retresponse.d == "") {
                }
                else {
                    succ_msg = JSON.parse(retresponse.d);
                }


            }


            if (succ_msg.length > 0) {
                alert(succ_msg);
                Empty();
                // $("#loader").hide();

            }


        },
        complete: function () {
            $("#loader").hide();
        },
        error: function (xhr, errorType, exception) {
            var responseText;
            try {
                responseText = jQuery.parseJSON(xhr.responseText);
                alert('error message' + responseText.Message);
            } catch (e) {
                responseText = xhr.responseText;
                alert(responseText);
            }
        }
    });

    //ajax fun end


    return retresponse;
}

function showLoader(loaderType) {

}
</script>--%>


<%--<script type="text/javascript">

</script>--%>


<%--<script type="text/javascript">
    $(function () {

        $('input[name="filetype"]').change(function () {
            Emptyexceptradio();
        })
        $("#dropsize").change(function () {
            Emptyexceptsize();
        })
        $('input[name="many"]').change(function () {
            Emptyexceptmany();
        })
        $("#uploadfile").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var dropsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");
                return false;
            }
            else if (dropsize.val() == "00") {
                alert("Please Select Upload File size");
                dropsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple File");
                return false;
            }
            else {


            }
        });
        $("#uploadfile").change(function (e) {
            var filetype = $('input[name="filetype"]:checked').val();
            var fileallow = $('input[name="many"]:checked').val();

            if (fileallow == "single" && (filetype == "jpg" || filetype == "jpeg" || filetype == "png")) {
                var fileTypes = ['jpg', 'jpeg', 'png'];
                //$("input:file").change(function (evt) {
                var parentEl = $(this).parent();
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;

                if (FileReader && files && files.length) {
                    var fr = new FileReader();
                    var extension = files[0].name.split('.').pop().toLowerCase();
                    fr.onload = function (e) {
                        success = fileTypes.indexOf(extension) > -1;
                        if (success)
                            $("#showimg").show();
                        $("#showimg").append('<img src="' + fr.result + '" class="preview"/>');
                    }
                    fr.onloadend = function (e) {
                        console.debug("Load End");
                    }
                    fr.readAsDataURL(files[0]);
                }

                ValidateUploadFiles();

                // });
            }
            else if (fileallow == "single" && filetype == "pdf") {
                var pdfjsLib = window['pdfjs-dist/build/pdf'];
                // The workerSrc property shall be specified.
                pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
                // if (nofiles == "single") {
                //  $("input:file").change(function (e) {
                var file = e.target.files[0]
                if (file.type == "application/pdf") {
                    $("#showpdf").show();
                    var fileReader = new FileReader();
                    fileReader.onload = function () {
                        var pdfData = new Uint8Array(this.result);
                        // Using DocumentInitParameters object to load binary data.
                        var loadingTask = pdfjsLib.getDocument({ data: pdfData });
                        loadingTask.promise.then(function (pdf) {
                            console.log('PDF loaded');

                            // Fetch the first page
                            var pageNumber = 1;
                            pdf.getPage(pageNumber).then(function (page) {
                                console.log('Page loaded');

                                var scale = 1.5;
                                var viewport = page.getViewport({ scale: scale });

                                // Prepare canvas using PDF page dimensions
                                var canvas = $("#pdfViewer")[0];
                                var context = canvas.getContext('2d');
                                canvas.height = viewport.height;
                                canvas.width = viewport.width;

                                // Render PDF page into canvas context
                                var renderContext = {
                                    canvasContext: context,
                                    viewport: viewport
                                };
                                var renderTask = page.render(renderContext);
                                renderTask.promise.then(function () {
                                    console.log('Page rendered');
                                });

                            });
                        }, function (reason) {
                            // PDF loading error
                            console.error(reason);
                        });
                    };
                    fileReader.readAsArrayBuffer(file);
                    ValidateUploadFiles();
                }
                else {

                }
                // });
            }
            else {
                ValidateUploadFiles();
            }
        });

        $("#btnupload").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var dropsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");
                return false;
            }
            else if (dropsize.val() == "00") {
                alert("Please Select Upload File Size");
                dropsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple Files");
                return false;
            }
            else if (fileupload.val() == "" || null || undefined) {
                alert("Please Choose Files to Upload");
                fileupload.focus();
                return false;
            }
            else {
                //Savefiles();
                $("#loader").show().delay(2500).queue(function (n) {
                    //alert("successfully uploaded"); $(this).hide(); n();
                })
                // var lbltext = $("#Label1").html();
                //$('#<%=lblmsg.ClientID%>').html();


            }

        })


    })

var ValidateUploadFiles = () => {
    var nofiles = $('input[name="many"]:checked').val();
    var filetype = $('input[name="filetype"]:checked').val();
    //if (nooffiles == "single" && typeofile == "jpg" || "jpeg" || "png") {
    //}
    var files = $("#uploadfile");
    var size = $("#dropsize").val();
    if (files.val() != '') {
        var count_of = files.get(0).files.length;
        if (nofiles == "single" && count_of > 1) {
            alert("Please Select Only 1 File");
            filevalclear();
            // $("#FileUpLoad1").val("");
            return false;
        }
        else {
            for (var i = 0; i < files.get(0).files.length; ++i) {

                var filename = files.get(0).files[i].name;
                var sizeinbytes = files.get(0).files[i].size;
                var filesize = (sizeinbytes / (1024 * 1024)).toFixed(2);
                //alert(filesize);
                var extension = filename.split('.').pop().toLowerCase();
                //var regex = /^([A-Za-z0-9_ ])+(.pdf|.jpeg|.jpg|.png|.doc|.docx|.xlsx|.xls)$/;
                //var regex = /^([A-Za-z0-9_ ])+(.pdf|.jpeg|.jpg|.png|.doc|.docx|.xlsx|.xls)$/;
                var regexn = /^([A-Za-z0-9_ ])+(.)((pdf)|(jpg)|(jpeg)|(png)|(doc)|(docx)|(xls)|(xlsx))/;
                var f = $("#uploadfile").val();
                if ((!regexn.test(filename))) {
                    alert("File Name shouldn't have Special Characters");
                    filevalclear();
                    return false;
                }
                if (Math.fround(filesize) <= Math.fround(size)) {
                    if (filetype.indexOf(extension) == -1) {
                        alert("Please Upload Selected File Format type only i.e," + filetype);
                        filevalclear();
                        $("#showpdf").hide();
                        $("#showimg").hide();
                        //ClearCanvas();
                        return false;
                    }

                }
                else {
                    alert("File Size shouldn't be Greater than Selected Size");
                    filevalclear();
                    return false;
                }
            }
        }

    }
    else {
        alert("Please Upload a File");
        filevalclear();
        return false;
    }
}
$("#btndiscard").click(function () {
    Empty();
})
var Emptyexceptradio = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    ClearCanvas();
}
var Emptyexceptsize = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
    ClearCanvas();
}
var Emptyexceptmany = function () {
    $('#uploadfile').val("");
    ClearCanvas();
}
var Empty = function () {

    $('#uploadfile').val("");
    $('input[name="filetype"]').prop("checked", false);
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    ClearCanvas();
}
var ClearCanvas = () => {

    $("#showpdf").hide();
    $("#showimg").hide();
}

var filevalclear = () => {
    $('#uploadfile').val("");
    ClearCanvas();
}
var Savefiles = () => {//fun start
    var Result = Ajaxfunctioncall_Withoutparams("FileUpload.aspx", "FileUploadSave");
}
function Ajaxfunctioncall_Withoutparams(pagename, methodname) {
    var retresponse = '';
    var urlmethod = "/" + methodname; //  '/SaveValues'; 
    //ajax fun start

    $.ajax({
        type: "POST",
        url: pagename + urlmethod, // '/SaveEvent',
        data: {},
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        beforeSend: function () {

            $("#loader").show();
            //  Checklogoutsession();
        },
        success: function (data) {
            //    debugger;
            var msg = data.d;
            // alert('Your Request Successfully'); 
            retresponse = data;
            if (retresponse != '[]') {
                if (retresponse.d == "") {
                }
                else {
                    succ_msg = JSON.parse(retresponse.d);
                }


            }


            if (succ_msg.length > 0) {
                alert(succ_msg);
                Empty();
                // $("#loader").hide();

            }


        },
        complete: function () {
            $("#loader").hide();
        },
        error: function (xhr, errorType, exception) {
            var responseText;
            try {
                responseText = jQuery.parseJSON(xhr.responseText);
                alert('error message' + responseText.Message);
            } catch (e) {
                responseText = xhr.responseText;
                alert(responseText);
            }
        }
    });

    //ajax fun end


    return retresponse;
}




</script>--%>



<%--<script type="text/javascript">

</script>--%>


<%--<script type="text/javascript">

    $(function () {
        $('input[name="filetype"]').change(function () {
            Emptyexceptradio();
        })
        $("#dropsize").change(function () {
            Emptyexceptsize();
        })
        $('input[name="many"]').change(function () {
            Emptyexceptmany();
        })
        $("#uploadfile").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var size = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");

                return false;
            }

            else if (size.val() == "00") {
                alert("Please Select File Size");
                size.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple Files");
                return false;
            }
        });

        // to retrive values
        //$("#uploadfile").change(function () {
        function ValidateUploadFiles() {
            var nofiles = $('input[name="many"]:checked').val();
            var filetype = $('input[name="filetype"]:checked').val();
            var size = $("#dropsize").val();
            var files = $("#uploadfile");
            if ($(this).val() != '') {
                var count_of = $(this).get(0).files.length;
                if (nofiles == "single" && count_of > 1) {
                    alert("Please Select only 1 file");
                    $("#uploadfile").val("");
                    return false;
                }
                else {
                    for (var i = 0; i < files.get(0).files.length; ++i) {

                        var filename = files.get(0).files[i].name;
                        var sizeinbytes = files.get(0).files[i].size;
                        var filesize = (sizeinbytes / (1024 * 1024)).toFixed(2);
                        //for (var i = 0; i < $(this).get(0).files.length; ++i) {

                        //    var filename = $(this).get(0).files[i].name;
                        //    var sizeinbytes = $(this).get(0).files[i].size;
                        //    var filesize = (sizeinbytes / (1024 * 1024)).toFixed(2);

                        //alert(filesize);
                        //var extension = filename.split('.').pop().toLowerCase();
                        var extension = filename.split('.').pop().toLowerCase();
                        var regex = /^[A-Za-z0-9. ]+$/;
                        var f = $("#uploadfile").val();

                        var regexn = /^([A-Za-z0-9_ ])+(.)((pdf)|(jpg)|(jpeg)|(png)|(doc)|(docx)|(xls)|(xlsx))$/;

                        if (!regex.test(filename)) {
                            //alert("1.FileName shouldn't Contain special characters \n 2.FileName Don't allow  Two Dots");
                            alert("FileName Shouldn't Contain Special Characters");
                            fileclear();
                            return false;
                        }
                        if (!regexn.test(filename)) {
                            //alert("1.FileName shouldn't Contain special characters \n 2.FileName Don't allow  Two Dots");
                            alert("File Format Allowed Types Only i.e," + filetype);
                            fileclear();
                            $("#showimg").hide();
                            $("#showpdf").hide();
                            return false;
                        }

                        //var f = $("#uploadfile").val();
                        //if (filesize <= size) {
                        if (Math.fround(filesize) <= Math.fround(size)) {
                            if (filetype.indexOf(extension) == -1) {
                                alert("Please Upload Selected File Format only i.e," + filetype);
                                fileclear();
                                $("#showimg").hide();
                                $("#showpdf").hide();
                                return false;
                            }
                        }
                        else {
                            alert("File  Shouldn't be greater than Selected size");
                            fileclear();
                            $("#showimg").hide();
                            $("#showpdf").hide();
                            return false;
                        }
                    }
                }

            }
            else {
                alert("Please Upload a File");
                fileclear();
                $("#showimg").hide();
                $("#showpdf").hide();
                return false;

            }

        }
        // })

        $("#uploadfile").change(function (e) {
            var filetype = $('input[name="filetype"]:checked').val();
            var fileallow = $('input[name="many"]:checked').val();

            if (fileallow == "single" && (filetype == "jpg" || filetype == "jpeg" || filetype == "png")) {
                var fileTypes = ['jpg', 'jpeg', 'png'];
                //$("input:file").change(function (evt) {
                var parentEl = $(this).parent();
                var tgt = e.target || window.event.srcElement,
                    files = tgt.files;

                // alert(nofiles);
                //acceptable file types

                // if (nofiles == "single") {
                // FileReader support
                if (FileReader && files && files.length) {
                    var fr = new FileReader();
                    var extension = files[0].name.split('.').pop().toLowerCase();
                    fr.onload = function (e) {
                        success = fileTypes.indexOf(extension) > -1;
                        if (success)
                            $("#showimg").show();
                        $("#showimg").append('<img src="' + fr.result + '" class="preview"/>');
                    }
                    fr.onloadend = function (e) {
                        console.debug("Load End");
                    }
                    fr.readAsDataURL(files[0]);
                }

                ValidateUploadFiles();

                // });
            }
            else if (fileallow == "single" && filetype == "pdf") {
                var pdfjsLib = window['pdfjs-dist/build/pdf'];
                // The workerSrc property shall be specified.
                pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
                // if (nofiles == "single") {
                //  $("input:file").change(function (e) {
                var file = e.target.files[0]
                if (file.type == "application/pdf") {
                    $("#showpdf").show();
                    var fileReader = new FileReader();
                    fileReader.onload = function () {
                        var pdfData = new Uint8Array(this.result);
                        // Using DocumentInitParameters object to load binary data.
                        var loadingTask = pdfjsLib.getDocument({ data: pdfData });
                        loadingTask.promise.then(function (pdf) {
                            console.log('PDF loaded');

                            // Fetch the first page
                            var pageNumber = 1;
                            pdf.getPage(pageNumber).then(function (page) {
                                console.log('Page loaded');

                                var scale = 1.5;
                                var viewport = page.getViewport({ scale: scale });

                                // Prepare canvas using PDF page dimensions
                                var canvas = $("#pdfViewer")[0];
                                var context = canvas.getContext('2d');
                                canvas.height = viewport.height;
                                canvas.width = viewport.width;

                                // Render PDF page into canvas context
                                var renderContext = {
                                    canvasContext: context,
                                    viewport: viewport
                                };
                                var renderTask = page.render(renderContext);
                                renderTask.promise.then(function () {
                                    console.log('Page rendered');
                                });

                            });
                        }, function (reason) {
                            // PDF loading error
                            console.error(reason);
                        });
                    };
                    fileReader.readAsArrayBuffer(file);
                    ValidateUploadFiles();
                }
                else {

                }
                // });
            }
            else {
                ValidateUploadFiles();
            }
        });

        $("#btnupload").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var dropsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");
                return false;
            }
            else if (dropsize.val() == "00") {
                alert("Please Select File Size");
                dropsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple Files");
                return false;
            }
            else if (fileupload.val() == "" || null || undefined) {
                //alert("Please Choose Files to upload");
                alert("Please Choose Files");
                fileupload.focus();
                return false;
            }
            else {
                //Savefiles();
                $("#loader").show().delay(2500).queue(function (n) {
                    //alert("successfully uploaded"); $(this).hide(); n();
                    return false;
                })
            }

        });
    })
//show();
//to valeues empty
$("#btndiscard").click(function () {
    Empty();
    window.location == true;
})
var Emptyexceptradio = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    $("#showimg").hide();
    $("#showpdf").hide();
}
var Emptyexceptsize = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
    $("#showimg").hide();
    $("#showpdf").hide();
}
var Emptyexceptmany = function () {
    $('#uploadfile').val("");
    $("#showimg").hide();
    $("#showpdf").hide();
}
var Empty = function () {
    $('#uploadfile').val("");
    $('input[name="filetype"]').prop("checked", false);
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    $("#showimg").hide();
    $("#showpdf").hide();
}
$(function () {

    let nooffiles = $('input[name="many"]:checked').val();
    let typeofile = $('input[name="filetype"]:checked').val();
    var fileTypes = ['jpg', 'jpeg', 'png'];
    $("input:file").change(function (evt) {
        var parentEl = $(this).parent();
        var tgt = evt.target || window.event.srcElement,
            files = tgt.files;
        if (FileReader && files && files.length) {
            var fr = new FileReader();
            var extension = files[0].name.split('.').pop().toLowerCase();
            fr.onload = function (e) {
                success = fileTypes.indexOf(extension) > -1;
                if (success)
                    $("#showimg").show();
                $("#showimg").append('<img src="' + fr.result + '" class="preview"/>');
            }
            fr.onloadend = function (e) {
                console.debug("Load End");
            }
            fr.readAsDataURL(files[0]);
        }



    });


    var pdfjsLib = window['pdfjs-dist/build/pdf'];
    // The workerSrc property shall be specified.
    pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
    // if (nofiles == "single") {
    $("input:file").change(function (e) {
        var file = e.target.files[0]
        if (file.type == "application/pdf") {
            $("#showpdf").show();
            var fileReader = new FileReader();
            fileReader.onload = function () {
                var pdfData = new Uint8Array(this.result);
                // Using DocumentInitParameters object to load binary data.
                var loadingTask = pdfjsLib.getDocument({ data: pdfData });
                loadingTask.promise.then(function (pdf) {
                    console.log('PDF loaded');
                    // Fetch the first page
                    var pageNumber = 1;
                    pdf.getPage(pageNumber).then(function (page) {
                        console.log('Page loaded');

                        var scale = 1.5;
                        var viewport = page.getViewport({ scale: scale });

                        // Prepare canvas using PDF page dimensions
                        var canvas = $("#pdfViewer")[0];
                        var context = canvas.getContext('2d');
                        canvas.height = viewport.height;
                        canvas.width = viewport.width;

                        // Render PDF page into canvas context
                        var renderContext = {
                            canvasContext: context,
                            viewport: viewport
                        };
                        var renderTask = page.render(renderContext);
                        renderTask.promise.then(function () {
                            console.log('Page rendered');
                        });
                    });
                }, function (reason) {
                    // PDF loading error
                    console.error(reason);
                });
            };
            fileReader.readAsArrayBuffer(file);
        }
        else {

        }
    });



})

//clear values
var fileclear = () => {
    $("#uploadfile").val("");
}



//var Savefiles = () => {//fun start
//    var Result = Ajaxfunctioncall_Withoutparams("FileUpload.aspx", "FileUploadSave");
//}

//function Ajaxfunctioncall_Withoutparams(pagename, methodname) {
//    var retresponse = '';
//    var urlmethod = "/" + methodname; //  '/SaveValues'; 
//    //ajax fun start

//    $.ajax({
//        type: "POST",
//        url: pagename + urlmethod, // '/SaveEvent',
//        data: {},
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        async: true,
//        beforeSend: function () {

//            $("#loader").show();
//            //  Checklogoutsession();
//        },
//        success: function (data) {
//            //    debugger;
//            var msg = data.d;
//            // alert('Your Request Successfully'); 
//            retresponse = data;
//            if (retresponse != '[]') {
//                if (retresponse.d == "") {
//                }
//                else {
//                    succ_msg = JSON.parse(retresponse.d);
//                }


//            }


//            if (succ_msg.length > 0) {
//                alert(succ_msg);
//                Empty();
//                // $("#loader").hide();

//            }


//        },
//        complete: function () {
//            $("#loader").hide();
//        },
//        error: function (xhr, errorType, exception) {
//            var responseText;
//            try {
//                responseText = jQuery.parseJSON(xhr.responseText);
//                alert('error message' + responseText.Message);
//            } catch (e) {
//                responseText = xhr.responseText;
//                alert(responseText);
//            }
//        }
//    });

//    //ajax fun end


//    return retresponse;
//}
</script>--%>



<%--<script type="text/javascript">

    $(function () {
        $('input[name="filetype"]').change(function () {
            Emptyexceptradio();
        })
        $("#dropsize").change(function () {
            Emptyexceptsize();
        })
        $('input[name="many"]').change(function () {
            Emptyexceptmany();
        })
        $("#uploadfile").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var size = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");

                return false;
            }
                //else if (document.getElementById("dropsize").value == 0) {
                //    alert("Please select Size");
                //    document.getElementById("dropsize").focus();
                //    return false;
                //}
            else if (size.val() == "00") {
                alert("Please Select File Size");
                size.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple Files");
                return false;
            }
        });
        $("#uploadfile").change(function () {

            var nofiles = $('input[name="many"]:checked').val();
            var filetype = $('input[name="filetype"]:checked').val();
            var size = $("#dropsize").val();
            var files = $("#uploadfile");
            if ($(this).val() != '') {
                var count_of = files.get(0).files.length;
                if (nofiles == "single" && count_of > 1) {
                    alert("Please Select only 1 file");
                    $("#uploadfile").val("");
                    return false;
                }
                else {
                    for (var i = 0; i < $(this).get(0).files.length; ++i) {

                        var filename = $(this).get(0).files[i].name;
                        var sizeinbytes = $(this).get(0).files[i].size;
                        var filesize = (sizeinbytes / (1024 * 1024)).toFixed(2);
                        //alert(filesize);
                        //var extension = filename.split('.').pop().toLowerCase();
                        var extension = filename.split('.').pop().toLowerCase();
                        var regex = /^[A-Za-z0-9. ]+$/;
                        var f = $("#uploadfile").val();

                        var regexn = /^([A-Za-z0-9_ ])+(.)((pdf)|(jpg)|(jpeg)|(png)|(doc)|(docx)|(xls)|(xlsx))$/;

                        if (!regex.test(filename)) {
                            //alert("1.FileName shouldn't Contain special characters \n 2.FileName Don't allow  Two Dots");
                            alert("FileName Shouldn't Contain Special Characters");
                            fileclear();
                            $("#preview").hide();
                            $("#previwpdf").hide();
                            return false;
                        }
                        if (!regexn.test(filename)) {
                            //alert("1.FileName shouldn't Contain special characters \n 2.FileName Don't allow  Two Dots");
                            alert("File Format Allowed Types Only i.e," + filetype);
                            fileclear();
                            $("#preview").hide();
                            $("#previwpdf").hide();
                            return false;
                        }

                        var f = $("#uploadfile").val();
                        if (filesize <= size) {
                            //if (Math.fround(filesize) <= Math.fround(size)) {
                            if (filetype.indexOf(extension) == -1) {
                                alert("Please Upload Selected File Format only i.e," + filetype);
                                fileclear();
                                $("#preview").hide();
                                $("#previwpdf").hide();
                                return false;
                            }
                        }
                        else {
                            alert("File  Shouldn't be greater than Selected size");
                            fileclear();
                            return false;
                        }
                    }
                }

            }
            else {
                alert("Please Upload a File");
                fileclear();
                return false;

            }
        })


        $("#btnupload").click(function () {
            var filetype = $('input[name="filetype"]:checked').length;
            var dropsize = $("#dropsize");
            var fileallow = $('input[name="many"]:checked').length;
            var fileupload = $("#uploadfile");

            if (filetype == 0) {
                alert("Please Select File Format");
                return false;
            }
            else if (dropsize.val() == "00") {
                alert("Please Select File Size");
                dropsize.focus();
                return false;
            }
            else if (fileallow == 0) {
                alert("Please Select Single/Multiple Files");
                return false;
            }
            else if (fileupload.val() == "" || null || undefined) {
                //alert("Please Choose Files to upload");
                alert("Please Choose Files");
                fileupload.focus();
                return false;
            }
            else {
                //Savefiles();
                $("#loader").show().delay(2500).queue(function (n) {
                    //alert("successfully uploaded"); $(this).hide(); n();
                    return false;
                })
            }

        })
    })
//show();
$("#btndiscard").click(function () {
    Empty();
    window.location == true;
})
var Emptyexceptradio = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
    $('#preview').hide();
    $('#previewpdf').hide();
}
var Emptyexceptsize = function () {
    $('#uploadfile').val("");
    $('input[name="many"]').prop("checked", false);
}
var Emptyexceptmany = function () {
    $('#uploadfile').val("");
}
var Empty = function () {
    $('#uploadfile').val("");
    $('input[name="filetype"]').prop("checked", false);
    $('input[name="many"]').prop("checked", false);
    $("#dropsize").val("00");
}


$(function () {

    let nooffiles = $('input[name="many"]:checked').val();
    let typeofile = $('input[name="filetype"]:checked').val();
    var fileTypes = ['jpg', 'jpeg', 'png'];
    $("input:file").change(function (evt) {
        var parentEl = $(this).parent();
        var tgt = evt.target || window.event.srcElement,
            files = tgt.files;
        if (FileReader && files && files.length) {
            var fr = new FileReader();
            var extension = files[0].name.split('.').pop().toLowerCase();
            fr.onload = function (e) {
                success = fileTypes.indexOf(extension) > -1;
                if (success)
                    $("#preview").show();
                $("#preview").append('<img src="' + fr.result + '" class="preview"/>');
            }
            fr.onloadend = function (e) {
                console.debug("Load End");
            }
            fr.readAsDataURL(files[0]);
        }



    });


    var pdfjsLib = window['pdfjs-dist/build/pdf'];
    // The workerSrc property shall be specified.
    pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://mozilla.github.io/pdf.js/build/pdf.worker.js';
    // if (nofiles == "single") {
    $("input:file").change(function (e) {
        var file = e.target.files[0]
        if (file.type == "application/pdf") {
            $("#previewpdf").show();
            var fileReader = new FileReader();
            fileReader.onload = function () {
                var pdfData = new Uint8Array(this.result);
                // Using DocumentInitParameters object to load binary data.
                var loadingTask = pdfjsLib.getDocument({ data: pdfData });
                loadingTask.promise.then(function (pdf) {
                    console.log('PDF loaded');
                    // Fetch the first page
                    var pageNumber = 1;
                    pdf.getPage(pageNumber).then(function (page) {
                        console.log('Page loaded');

                        var scale = 1.5;
                        var viewport = page.getViewport({ scale: scale });

                        // Prepare canvas using PDF page dimensions
                        var canvas = $("#pdfViewer")[0];
                        var context = canvas.getContext('2d');
                        canvas.height = viewport.height;
                        canvas.width = viewport.width;

                        // Render PDF page into canvas context
                        var renderContext = {
                            canvasContext: context,
                            viewport: viewport
                        };
                        var renderTask = page.render(renderContext);
                        renderTask.promise.then(function () {
                            console.log('Page rendered');
                        });
                    });
                }, function (reason) {
                    // PDF loading error
                    console.error(reason);
                });
            };
            fileReader.readAsArrayBuffer(file);
        }
        else {

        }
    });



})



$(function () {
    //$("#uploadfile").change(function (e) {
    var filetype = $('input[name="filetype"]:checked').val();
    var fileallow = $('input[name="many"]:checked').val();

    if (fileallow == "multiple") {
        $("#showimg").hide();
        $("#showpdf").hide();
    }
    //});
});




var fileclear = () => {
    $("#uploadfile").val("");
}



//var Savefiles = () => {//fun start
//    var Result = Ajaxfunctioncall_Withoutparams("FileUpload.aspx", "FileUploadSave");
//}

//function Ajaxfunctioncall_Withoutparams(pagename, methodname) {
//    var retresponse = '';
//    var urlmethod = "/" + methodname; //  '/SaveValues'; 
//    //ajax fun start

//    $.ajax({
//        type: "POST",
//        url: pagename + urlmethod, // '/SaveEvent',
//        data: {},
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        async: true,
//        beforeSend: function () {

//            $("#loader").show();
//            //  Checklogoutsession();
//        },
//        success: function (data) {
//            //    debugger;
//            var msg = data.d;
//            // alert('Your Request Successfully'); 
//            retresponse = data;
//            if (retresponse != '[]') {
//                if (retresponse.d == "") {
//                }
//                else {
//                    succ_msg = JSON.parse(retresponse.d);
//                }


//            }


//            if (succ_msg.length > 0) {
//                alert(succ_msg);
//                Empty();
//                // $("#loader").hide();

//            }


//        },
//        complete: function () {
//            $("#loader").hide();
//        },
//        error: function (xhr, errorType, exception) {
//            var responseText;
//            try {
//                responseText = jQuery.parseJSON(xhr.responseText);
//                alert('error message' + responseText.Message);
//            } catch (e) {
//                responseText = xhr.responseText;
//                alert(responseText);
//            }
//        }
//    });

//    //ajax fun end


//    return retresponse;
//}
</script>--%>
