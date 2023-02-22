function soloNumeros(e) {
    var key = window.Event ? e.which : e.keyCode
    return (key >= 48 && key <= 57)
}


//var format = function (time, format) {
function ConvEFDate(time, format) {
    if (time) {
        time = time.match(/\((.*)\)/);
        time = parseInt(time[1]);

        var t = new Date(time);
        t.setMinutes(t.getMinutes() + t.getTimezoneOffset())
        var tf = function (i) { return (i < 10 ? '0' : '') + i };
        return format.replace(/yyyy|MM|dd|HH|mm|ss/g, function (a) {
            switch (a) {
                case 'yyyy':
                    return tf(t.getFullYear());
                    break;
                case 'MM':
                    return tf(t.getMonth() + 1);
                    break;
                case 'mm':
                    return tf(t.getMinutes());
                    break;
                case 'dd':
                    return tf(t.getDate());
                    break;
                case 'HH':
                    return tf(t.getHours());
                    break;
                case 'ss':
                    return tf(t.getSeconds());
                    break;
            }
        })
    } else {
        return "";
    }
}

function MNotif(Mensaje, Tipo) {
    new PNotify({
        title: 'Información',
        text: Mensaje,
        type: Tipo,
        delay: 5000 //1500
    });
}

var isMobile = {
    Android: function () {
        return navigator.userAgent.match(/Android/i);
    },
    BlackBerry: function () {
        return navigator.userAgent.match(/BlackBerry/i);
    },
    iOS: function () {
        return navigator.userAgent.match(/iPhone|iPad|iPod/i);
    },
    Opera: function () {
        return navigator.userAgent.match(/Opera Mini/i);
    },
    Windows: function () {
        return navigator.userAgent.match(/IEMobile/i) || navigator.userAgent.match(/WPDesktop/i);
    },
    any: function () {
        return (isMobile.Android() || isMobile.BlackBerry() || isMobile.iOS() || isMobile.Opera() || isMobile.Windows());
    }
};


function UpdateTableRow(rData, Id, TablaGenerica, TablaID) {
    var rowId = $('#' + TablaID).dataTable().fnFindCellRowIndexes(Id, 0);
    if (rowId) {
        var tableRow = TablaGenerica.row(rowId);
        if (tableRow.length > 0) {
            TablaGenerica
                .row(tableRow)
                .data(rData)
                .draw(false);
        } else {
            TablaGenerica.row.add(rData).draw(false);
        }
    }
}


function AjaxGenerico(Id, Ruta, Datos) {
    $("#DivLoader").show();
    try {
        $.ajax({
            url: Ruta,
            type: 'POST',
            data: Datos,
            success: function (data) {
                RespuestaAjax(Id, data)
            }, error: function (xhr, type, error) {
                if (xhr.status == 401) {
                    var Login = window.location.protocol + "//" + window.location.host;
                    window.location.href = Login;
                    alert("Tu sesión ha finalizado")
                } else if (xhr.status == 500) {
                    $("#DivLoader").hide();
                    if (Id == 11) {
                        MNotif("Asegurece que el Proveedor este guardado", "warning")
                    }
                    else {
                        MNotif("Ocurrió un error al hacer la petición al servidor, f:" + Id, "error")
                    }
                }
            }
        });
    } catch (err) {
        $("#DivLoader").hide();
        MNotif("Ocurrió un error al hacer la petición al servidor, f:" + Id, "error")
    }
}


function AsignarDatosI(Datos) {
    console.log(Datos);
    $.each(Datos, function (key, value) {
        if ($("#" + key).length > 0) {
            var TI = $("#" + key)[0].type;
            if (TI == "text" || TI == "textarea") {
                $("#" + key).val(value);
                if ($("#Lbl" + key).length > 0)
                    $("#Lbl" + key).addClass("active");
            } else if (TI == "select-one") {
                $("#" + key).val(value).trigger("change");
            } else if (TI == "date") {
                if (key == "dateFechaNac")
                    $("#" + key).val(value);
                else
                    if (value) {
                        $("#" + key).val(ConvEFDate(value, "yyyy-MM-dd"))
                    } else {
                        $("#" + key).val("")
                    }
            } else if (TI == "checkbox") {
                if (value == true) {
                    $("#" + key).prop('checked', true);
                } else {
                    $("#" + key).prop('checked', false);
                }

            } else if (TI == "time") {
                if (value) {
                    var Hora = ('0' + value["Hours"]).slice(-2) + ":" + ('0' + value["Minutes"]).slice(-2) + ":" + ('0' + value["Seconds"]).slice(-2)
                    $("#" + key).val(Hora)
                } else {
                    $("#" + key).val("")
                }
            }
        }
    });
}

function AsignarDatosL(Datos) {
    $.each(Datos, function (key, value) {
        if ($("#" + key).length > 0) {
            if (key == "FechaIngreso" || key == "FechaEgreso") {
                $("#" + key).text(ConvEFDate(value, "dd/MM/yyyy"));
            } else {
                $("#" + key).text(value);
            }

        }
    });
}



function LimpiarInputDiv(DivID) {
    var CR = 0;
    var TdsInputs = $('#' + DivID).find(':input');
    for (i = 0; i < TdsInputs.length; i++) {
        var TInput = TdsInputs[i].type;
        if ($(TdsInputs[i]).hasClass("is-invalid"))
            $(TdsInputs[i]).removeClass("is-invalid");

        if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length > 0)
            $("#InputInvalid" + $(TdsInputs[i]).attr('id')).remove();
        if (TInput == "text" || TInput == "date" || TInput == "password" || TInput == "textarea" || TInput == "time" || TInput == "file") {
            $(TdsInputs[i]).val("")
            var InputId = $(TdsInputs[i]).attr("id");
            if ($("#Lbl" + InputId).length > 0)
                $("#Lbl" + InputId).removeClass("active");
        } else if(TInput == "checkbox") {
            $(TdsInputs[i]).prop('checked', false);
        } else if (TInput == "number") {
            $(TdsInputs[i]).val(0);
        }
    }
};

function LimpiarInputDiv2(DivID) {
    var TdsInputs = $('#' + DivID).find(':input');
    for (i = 0; i < TdsInputs.length; i++) {
        var TInput = TdsInputs[i].type;
        
        if (TInput == "text" || TInput == "textarea") {
            if ($(TdsInputs[i]).val() == "null") {
                $(TdsInputs[i]).val('');
            }
        
        }
    }
};

function LimpiarInputDiv3(DivID) {
    var CR = 0;
    var TdsInputs = $('#' + DivID).find(':input');
    for (i = 0; i < TdsInputs.length; i++) {
        var TInput = TdsInputs[i].type;
        if ($(TdsInputs[i]).hasClass("is-invalid"))
            $(TdsInputs[i]).removeClass("is-invalid");

        if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length > 0)
            $("#InputInvalid" + $(TdsInputs[i]).attr('id')).remove();
        if (TInput == "text" || TInput == "password" || TInput == "textarea" || TInput == "time" || TInput == "file") {
            $(TdsInputs[i]).val("")
            var InputId = $(TdsInputs[i]).attr("id");
            if ($("#Lbl" + InputId).length > 0)
                $("#Lbl" + InputId).removeClass("active");
        } else if (TInput == "checkbox") {
            $(TdsInputs[i]).prop('checked', false);
        } else if (TInput == "number") {
            $(TdsInputs[i]).val(0);
        }
    }
};

function RFechaClient(Fecha) {
    var today = "";
    if (Fecha) {
        var Fecha = Fecha.split("-")
        var day = ("0" + Fecha[2]).slice(-2);
        var month = ("0" + (Fecha[1])).slice(-2);
        today = (day) + "/" + (month) + "/" + Fecha[0];
    }
    return today;
}


function ValidaDivInputs(DivID) {
    var CR = 0;
    var TdsInputs = $('#' + DivID).find(':input');
    for (i = 0; i < TdsInputs.length; i++) {
        var TInput = TdsInputs[i].type;
        var EsReq = TdsInputs[i].required;
        if (EsReq == true) {
            if (TInput == "text" || TInput == "date" || TInput == "time" || TInput == "file" || TInput == "textarea") {
                if ($(TdsInputs[i]).val() == "" || !$(TdsInputs[i]).val()) {
                    var DivInput = $(TdsInputs[i]).parent();
                    if (!$(TdsInputs[i]).hasClass("is-invalid"))
                        $(TdsInputs[i]).addClass("is-invalid");

                    if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length == 0)
                        DivInput.append('<div class="invalid-feedback" id="InputInvalid' + $(TdsInputs[i]).attr('id') + '">* Campo requerido</div>')

                    if (CR == 0) {
                        $(TdsInputs[i]).focus();
                    }
                    CR++;
                } else {
                    if ($(TdsInputs[i]).hasClass("is-invalid"))
                        $(TdsInputs[i]).removeClass("is-invalid");

                    if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length > 0)
                        $("#InputInvalid" + $(TdsInputs[i]).attr('id')).remove();
                }
            } else if (TInput == "select-multiple" || TInput == "select-one") {
                if ($(TdsInputs[i]).val() == "" || !$(TdsInputs[i]).val() || $(TdsInputs[i]).val() == "0") {
                    var DivInput = $(TdsInputs[i]).parent();
                    //if (!$(TdsInputs[i]).hasClass("is-invalid"))
                    //    $(TdsInputs[i]).addClass("is-invalid");
                    var ChildrensDIv = DivInput.children();
                    var SelectSpan = $(ChildrensDIv[1]).children().children();
                    $(SelectSpan).css("border", "1px solid #dc3545");

                    if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length == 0)
                        DivInput.append('<div class="invalid-feedback" id="InputInvalid' + $(TdsInputs[i]).attr('id') + '">* Campo requerido</div>')

                    if (CR == 0) {
                        $(TdsInputs[i]).focus();
                    }
                    CR++;
                } else {
                    //if ($(TdsInputs[i]).hasClass("is-invalid"))
                    //    $(TdsInputs[i]).removeClass("is-invalid");
                    var DivInput = $(TdsInputs[i]).parent();
                    var ChildrensDIv = DivInput.children();
                    var SelectSpan = $(ChildrensDIv[1]).children().children();
                    $(SelectSpan).css("border", "");

                    if ($("#InputInvalid" + $(TdsInputs[i]).attr('id')).length > 0)
                        $("#InputInvalid" + $(TdsInputs[i]).attr('id')).remove();
                }
            } else if (TInput == "dfile") {

                alert("here")
            }
        }
    }
    return CR;
};


function OCEst(CID) {
    switch (CID) {
        case 1:
            return "#346094"
        case 2:
            return "#9ad058"
        case 3:
            return "#FF3300"
        case 4:
            return "#666666"
        default:
            return "#FFFFFF"
    }
}

function ObtenerPorcen(Num) {
    try {
        Num = parseFloat(Num);
        return Num.toFixed(2)
    } catch (err) {
        return 0;
    }
}

function LlenarSelect(result, SelectID) {
    var options = $("#" + SelectID);
    options.empty();
    $.each(result, function (item) {
        options.append($("<option />").val(result[item].Id).text(result[item].Valor));
    });
}

function LlenarSelectOE(result, SelectID, OEx) {
    var options = $("#" + SelectID);
    options.empty();
    options.append($("<option />").val(OEx[0].Id).text(OEx[0].Valor));
    $.each(result, function (item) {
        options.append($("<option />").val(result[item].Id).text(result[item].Valor));
    });
}

function LlenarSelectN(result, SelectID) {
    var options = $("#" + SelectID);
    options.empty();
    $.each(result, function (item) {
        options.append($("<option />").val(result[item].Valor).text(result[item].Valor));
    });
}

function ObtenerDiferencia(Fecha) {
    Fecha = ConvEFDate(Fecha, "yyyy-MM-dd HH:mm:ss")
    // get total seconds between the times
    var delta = Math.abs(new Date(Fecha) - new Date()) / 1000;

    // calculate (and subtract) whole days
    var days = Math.floor(delta / 86400);
    delta -= days * 86400;

    // calculate (and subtract) whole hours
    var hours = Math.floor(delta / 3600) % 24;
    delta -= hours * 3600;

    // calculate (and subtract) whole minutes
    var minutes = Math.floor(delta / 60) % 60;
    delta -= minutes * 60;

    // what's left is seconds
    var seconds = delta % 60;  // in theory the modulus is not required

    var StringUM = "";
    if (days > 0) {
        StringUM += days + " dias "
    }
    if (hours > 0) {
        StringUM += hours + " horas "
    }
    if (minutes > 0) {
        StringUM += minutes + " minutos "
    }
    if (!StringUM) {
        StringUM += "Hace un momento"
    } else {
        StringUM = "Hace " + StringUM
    }
    return StringUM;
}


function ConvertSeconds(Sec) {
    try {
        var seconds = parseInt(Sec, 10);

        if ($.isNumeric(seconds) && seconds > 0) {

            var days = Math.floor(seconds / (3600 * 24));
            seconds -= days * 3600 * 24;
            var hrs = Math.floor(seconds / 3600);
            seconds -= hrs * 3600;
            var mnts = Math.floor(seconds / 60);
            seconds -= mnts * 60;
            var Resultado = "";
            if (days > 0) {
                Resultado += days + " Dias, ";
            }
            if (hrs > 0) {
                Resultado += hrs + " Hrs, "
            }
            return Resultado + mnts + " Min";
        } else {
            return '';
        }

    } catch (err) {
        return '';
    }

}

function DatatableInitializeES(ITable, ColumnD, HE, scrollX) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            },


            buttons: [
                
            ],
            "columnDefs": ColumnD, scrollY: HE, "autoWidth": false, "scrollX": scrollX, dom: "<'ui grid'" +
                "<'row'" +
                "<'col-6'l>" +

                "<'col-5'f>" +
                "<'col-1'B>" +
                ">" +
                "<'row dt-table'" +
                "<'col-12'tr>" +
                ">" +
                "<'row'" +
                "<'col-6'i>" +
                "<'col-6'p>" +
                ">" +
                ">",


        });
        return NewDatatable;;
    }


}

function DatatableInitializeExcel(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": true, "scrollX": true,
            


        });
    }

    return NewDatatable;
}

function DatatableInitialize2(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": true, "scrollX": true,


        });
    }

    return NewDatatable;
}

function DatatableInitialize(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ ",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando solicitudes del _START_ al _END_ de un total de _TOTAL_ ",
                "sInfoEmpty": "Mostrando solicitudes del 0 al 0 de un total de 0 ",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": true, "scrollX": true,
            

        });
    }

    return NewDatatable;
}

function DatatableInitializeSumG(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ solicitudes",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando solicitudes del _START_ al _END_ de un total de _TOTAL_ solicitudes",
                "sInfoEmpty": "Mostrando solicitudes del 0 al 0 de un total de 0 solicitudes",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": true, "scrollX": true,
            //"columnDefs": ColumnD, scrollY: HE, "autoWidth": true, "scrollX": true,
            //"paging": false, dom: 'Bfrtip', "footer": true,
            "rowGroup": {
                startRender: null,
                endRender: function (rows, group) {
                    return group + ' (' + rows.count() + ')';
                },
                dataSrc: 4
            },
            buttons: [{
                extend: 'copyHtml5',
                titleAttr: 'Copiar',
                text: '<i class="fas fa-copy"></i>',
                fieldSeparator: ',',
                copySuccess: {
                    1: "Se copio un renglon",
                    _: " %d renglones copiados"
                }

            },'excel'],
            "footerCallback": function (row, data, start, end, display) {
                var api = this.api(), data;

                // Total over all pages *** This is where I'm having trouble ***
                total = api
                    .column(0)
                    .data()
                    .reduce(function (a, b) {
                        return a + b;
                    }, 0);

                // Update footer
                $(api.column(6).footer()).html(
                     ' ' + total + ' '
                );
            }
           

        });
    }

    return NewDatatable;
}



function DatatableInitializePrint(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sPrint": "Imprimir",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
                buttons: {
                    "copyTitle": "Datos copiados",
                    "copySuccess": " %d renglones copiados",
                }
            }, "rowGroup": {
                startRender: null,
                endRender: function (rows, group) {
                    return group + ' (' + rows.count() + ')';
                },
                dataSrc: 4
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": false, "scrollX": true,
            "footer": true, "paging": false,
            "searching": true,
            //dom: 'Bfrtip',
            //buttons: [
                
            //    {
            //        extend: 'excel',
            //        text: ' <i class="nav-icon fas fa-file-excel"></i>',
            //        titleAttr: 'Exportar a excel',
            //    }
            //],
            "footerCallback": function (row, data, start, end, display) {
                var api = this.api(), data;

                // Total over all pages *** This is where I'm having trouble ***
                total = api
                    .column(0)
                    .data()
                    .reduce(function (a, b) {
                        return a + b;
                    }, 0);

                // Update footer
                $(api.column(6).footer()).html(
                    ' ' + total + ' '
                );
            }
        });
    }
    return NewDatatable;
}

function DatatableInitializeCB(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ ",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando solicitudes del _START_ al _END_ de un total de _TOTAL_ ",
                "sInfoEmpty": "Mostrando solicitudes del 0 al 0 de un total de 0 ",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            },
            "columnDefs": ColumnD,
            //"select": { "style": "os", "selector": 'td:first-child' },
            scrollY: HE, "autoWidth": true, "scrollX": true,


        });
    }

    return NewDatatable;
}


//function DatatableInitialize3(ITable, ColumnD, HE) {
//    if (!$.fn.DataTable.isDataTable(ITable)) {
//        var NewDatatable = $(ITable).DataTable({

//            "language": {
//                "sProcessing": "Procesando...",
//                "sLengthMenu": "Mostrar _MENU_ registros",
//                "sZeroRecords": "No se encontraron resultados",
//                "sEmptyTable": "Ningún dato disponible en esta tabla",
//                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
//                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
//                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
//                "sInfoPostFix": "",
//                "sSearch": "Buscar:",
//                "sUrl": "",
//                "sInfoThousands": ",",
//                "sLoadingRecords": "Cargando...",
//                "oPaginate": {
//                    "sFirst": "Primero",
//                    "sLast": "Último",
//                    "sNext": "Siguiente",
//                    "sPrevious": "Anterior"
//                },
//                "oAria": {
//                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
//                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
//                },
//            }, "columnDefs": ColumnD, responsive: true, scrollY: HE, "autoWidth": false, "scrollX": true,
//            "bFilter": false,
//            "bInfo": false,            
//            scrollCollapse: true, "order": [[2, "desc"]], "aaSorting": []
//        });
//    }

//    return NewDatatable;
//}


function OnlyTableInitialize(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": false, "scrollX": true, "dom": 't'

        });
    }

    return NewDatatable;
}



function filename(path) {
    path = path.substring(path.lastIndexOf("/") + 1);
    return (path.match(/[^.]+(\.[^?#]+)?/) || [])[0];
}

function ReAcomodarF1(date, S, SN) {
    //var date = '21/01/2015';
    if (date) {
        var d = new Date(date + " 00:00:00");
        var dd = d.getDate();
        var mm = d.getMonth() + 1;
        var yy = d.getFullYear();
        return ('0' + dd).slice(-2) + SN + ('0' + mm).slice(-2) + SN + yy;
    } else {
        return "";
    }

}

function ReAcomodarF2(d, SN) {
    var dd = d.getDate();
    var mm = d.getMonth() + 1;
    var yy = d.getFullYear();
    return yy + SN + ('0' + mm).slice(-2) + SN + ('0' + dd).slice(-2);
}

function ReAcomodarF3(d, SN) {
    var dd = d.getDate();
    var mm = d.getMonth() + 1;
    var yy = d.getFullYear();
    return ('0' + dd).slice(-2) + SN + ('0' + mm).slice(-2) + SN + yy
}

function addDays(startDate, numberOfDays) {
    var returnDate = new Date(
        startDate.getFullYear(),
        startDate.getMonth(),
        startDate.getDate() + numberOfDays,
        startDate.getHours(),
        startDate.getMinutes(),
        startDate.getSeconds());
    return returnDate;
}

$(document).on("input", ".OnlyNumbers", function () {
    this.value = this.value.replace(/[^0-9]/g, '');
});
function convertHoras(hrs, min) {
    if (hrs < 10) {
        hrs = '0' + hrs;
    }
    if (min < 10) {
        min = '0' + min;
    }
    var horasP = hrs + ':' + min;
    return horasP;
}

function EmailValido(email) {
    var pattern = new RegExp(/^(("[\w-+\s]+")|([\w-+]+(?:\.[\w-+]+)*)|("[\w-+\s]+")([\w-+]+(?:\.[\w-+]+)*))(@((?:[\w-+]+\.)*\w[\w-+]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][\d]\.|1[\d]{2}\.|[\d]{1,2}\.))((25[0-5]|2[0-4][\d]|1[\d]{2}|[\d]{1,2})\.){2}(25[0-5]|2[0-4][\d]|1[\d]{2}|[\d]{1,2})\]?$)/i);
    return pattern.test(email);
};


function getAge(dateString) {
    var today = new Date();
    var birthDate = new Date(dateString);
    var age = today.getFullYear() - birthDate.getFullYear();
    var m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
        age--;
    }
    return age;
}


function FunKeyDown(e, Op) {
    var keyval;
    keyval = e.key;
    var KeyCod = e.keyCode;

    if (KeyCod != 37 && KeyCod != 39 && KeyCod != 38 && KeyCod != 40 && KeyCod != 9 && KeyCod != 17 && KeyCod != 18 && KeyCod != 20 && KeyCod != 16 && KeyCod != 8 && KeyCod != 46 && KeyCod != 219) {
        var pattern = "";
        var pattern2 = "";
        switch (Op) {
            case 0:
                pattern = "^[a-zA-Z,.\\s]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            case 1:
                pattern = "^[a-zA-Z.\\s]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            case 2:
                pattern = "^[a-zA-Z.,?¡¿!1-9\\s[]]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            case 3:
                pattern = "^[a-zA-Z1-9\\s]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            case 4:
                pattern = "^[a-zA-Z0-9\\s _]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            case 5:
                pattern = "^[a-zA-Z]*$"
                pattern2 = /^[\u00C0-\u00FF]+$/
                break;
            default:
        }

        if (keyval.match(pattern2) || keyval.match(pattern)) {
            return true;
        }
        else {
            return false;
        }
    } else {
        return true;
    }

}

function FunKeyUp(thisI, op) {
    var pattern = "";
    switch (op) {
        case 0:
            pattern = /[&\/\\#+()$~%'":*?<>{}'""0-9-´´@☺^]/g;
            break;
        case 1:
            pattern = /[<>]/g;
            break;
        case 2:
            pattern = /^(.)(.*)(.@.*)$/
        case 3:
            pattern = /[&\/\\#+()$~%'":*?<>{}'""'@¬\^`~´´.,-]/g;
        case 4:
            pattern = /[&\/\\#+()$~%'":*?<>{}'""'@¬\^`~´´.,-]/g;
    }
    if (op == 0) {
        var str = $(thisI).val();
        var NRE = str.replace(/[^a-zA-Z áéíóúÁÉÍÓÚñÑ0123456789]/g, "");
        $(thisI).val(NRE);
    }
    var ValorI = $(thisI).val();
    ValorI = ValorI.replace(pattern, '')

    if (op == 0 || op == 1 || op == 4)
        $(thisI).val(MayuscFL(ValorI))
    else if (op == 3)
        $(thisI).val(ValorI.toUpperCase())
    else
        $(thisI).val(ValorI.toLowerCase())
}

function MayuscFL(string) {
    return string.charAt(0).toUpperCase() + string.slice(1);
}

function AMPM(time) {
    var X = time.split(":");
    var h = X[0];
    var m = X[1];
    var timeN = h + m;
    var hours = timeN[0] + timeN[1];
    var min = timeN[2] + timeN[3];
    if (hours < 12) {
        return hours + ':' + min + ' AM';
    } else {
        hours = hours - 12;
        hours = (hours.length < 10) ? '0' + hours : hours;
        return hours + ':' + min + ' PM';
    }
}



function TableAdjust(Table) {
    setTimeout(function () {
        Table.columns.adjust()
            .responsive.recalc();
    }, 230);
}

function Load(acc) {
    if (acc == 0) {
        $("#DivLoader").show();
    } else {
        $("#DivLoader").hide();
    }

}

function formatMoney(n, c, d, t) {
    var c = isNaN(c = Math.abs(c)) ? 2 : c,
        d = d == undefined ? "." : d,
        t = t == undefined ? "," : t,
        s = n < 0 ? "-" : "",
        i = String(parseInt(n = Math.abs(Number(n) || 0).toFixed(c))),
        j = (j = i.length) > 3 ? j % 3 : 0;

    return s + (j ? i.substr(0, j) + t : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + t) + (c ? d + Math.abs(n - i).toFixed(c).slice(2) : "");
};

function MoneyFor(Amo) {
    Amo = parseFloat(Amo);
    if (!isNaN(Amo)) {

        return Amo.toFixed(2).toString().replace(/(\d)(?=(\d\d\d)+(?!\d))/g, "$1,")
    } else {
        return 0;
    }
}

function ReordenarFechaMex(Fecha) {
    var today = "";
    if (Fecha) {
        var Fecha = Fecha.split("-")
        var day = ("0" + Fecha[0]).slice(-2);
        var month = ("0" + (Fecha[1])).slice(-2);
        today = (day) + "/" + (month) + "/" + Fecha[2];
    }
    return today;
}

function DatatableInitialize2(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",

            }, "columnDefs": ColumnD, responsive: true, scrollY: HE, "autoWidth": false, "scrollX": true,
            "searching": false,
            "paging": false,
            "info": false,

        });
    }

    return NewDatatable;
}

function DatatableInitialize4(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ ",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando solicitudes del _START_ al _END_ de un total de _TOTAL_ ",
                "sInfoEmpty": "Mostrando solicitudes del 0 al 0 de un total de 0 ",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                responsive: true,
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, scrollY: HE, "autoWidth": false, "scrollX": true,


        });
    }

    return NewDatatable;
}

function DatatableInitialize3(ITable, ColumnD, HE) {
    if (!$.fn.DataTable.isDataTable(ITable)) {
        var NewDatatable = $(ITable).DataTable({
            "language": {
                "sProcessing": "Procesando...",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "sInfoFiltered": "(filtrado de un total de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                },
            }, "columnDefs": ColumnD, responsive: true, scrollY: HE, "autoWidth": false, "scrollX": true,
            "searching": false,
            "paging": false,
            "info": false,
            scrollCollapse: true, "order": [], "aaSorting": []
        });
    }

    return NewDatatable;
}


//Función para validar un RFC
// Devuelve el RFC sin espacios ni guiones si es correcto
// Devuelve false si es inválido
// (debe estar en mayúsculas, guiones y espacios intermedios opcionales)
function rfcValido(rfc, aceptarGenerico = true) {
    const re = /^([A-ZÑ&]{3,4}) ?(?:- ?)?(\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])) ?(?:- ?)?([A-Z\d]{2})([A\d])$/;
    var validado = rfc.match(re);

    if (!validado)  //Coincide con el formato general del regex?
        return false;

    //Separar el dígito verificador del resto del RFC
    const digitoVerificador = validado.pop(),
        rfcSinDigito = validado.slice(1).join(''),
        len = rfcSinDigito.length,

        //Obtener el digito esperado
        diccionario = "0123456789ABCDEFGHIJKLMN&OPQRSTUVWXYZ Ñ",
        indice = len + 1;
    var suma,
        digitoEsperado;

    if (len == 12) suma = 0
    else suma = 481; //Ajuste para persona moral

    for (var i = 0; i < len; i++)
        suma += diccionario.indexOf(rfcSinDigito.charAt(i)) * (indice - i);
    digitoEsperado = 11 - suma % 11;
    if (digitoEsperado == 11) digitoEsperado = 0;
    else if (digitoEsperado == 10) digitoEsperado = "A";

    //El dígito verificador coincide con el esperado?
    // o es un RFC Genérico (ventas a público general)?
    if ((digitoVerificador != digitoEsperado)
        && (!aceptarGenerico || rfcSinDigito + digitoVerificador != "XAXX010101000"))
        return false;
    else if (!aceptarGenerico && rfcSinDigito + digitoVerificador == "XEXX010101000")
        return false;
    return rfcSinDigito + digitoVerificador;
}


//Handler para el evento cuando cambia el input
// -Lleva la RFC a mayúsculas para validarlo
// -Elimina los espacios que pueda tener antes o después
function validarInputRFC(input) {
    try {
        var rfc = input.trim().toUpperCase();

        var rfcCorrecto = rfcValido(rfc);   // ⬅️ Acá se comprueba

        if (rfcCorrecto) {
            //valido = "Válido";
            //resultado.classList.add("ok");
            return 1;
        } else {
            //valido = "No válido"
            //resultado.classList.remove("ok");
            return 0;
        }
    } catch (err) {
        alert("Ocurrió un error al verificar el EFC")
    }


    //resultado.innerText = "RFC: " + rfc
    //    + "\nResultado: " + rfcCorrecto
    //    + "\nFormato: " + valido;
}




function Mascara() {
    $("#telCoor").unmask();
    var number = $("#telCoor").val();
    var first = number.toString()[1];
    var second = number.toString()[2];
    var two = first + second;
    if (two == 35 || two == 55 || two == 81) {
        $('#telCoor').mask('(00) 0000-0000');
    }
    else {
        $('#telCoor').mask('(000) 000-0000');
    }
}

function isNumber2(evt) {
    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;

    if (charCode == 46)//punto decimal
        return true;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        //if (charCode == 32 || charCode == 40 || charCode == 41) {
        //    return true;
        //}
        return false;
    }
    return true;
}


function isNumber(evt) {
    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        //if (charCode == 32 || charCode == 40 || charCode == 41) {
        //    return true;
        //}
        return false;
    }
    return true;
}

function isNumber2(evt) {//numeros () y espacios en blanco
    event = (event) ? evt : window.event;
    var key = event.keyCode;
    return ((key >= 65 && key <= 90) || key == 8);
}

function isLetter(evt) {
    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    //console.log(charCode);
    if (charCode == 180)
        return false;
    if (charCode > 96 && charCode < 123 || charCode == 241 || charCode == 180 || charCode == 225
        || charCode == 233 || charCode == 237 || charCode == 243 || charCode == 250 || (charCode > 64 && charCode < 91) || charCode == 209
        || charCode == 193 || charCode == 201 || charCode == 205 || charCode == 211 || charCode == 218 || charCode == 32 || charCode == 44
        || charCode == 46 || charCode == 180) {
        //if (charCode == 32 || charCode == 40 || charCode == 41) {
        //    return true;
        //}
        return true ;
    }
    return false;
}

function validateEmail(email) {
    var re = /^(([^<>()\[\]\\.,;:\s@@"]+(\.[^<>()\[\]\\.,;:\s@@"]+)*)|(".+"))@@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    return re.test(String(email).toLowerCase());
}

/**
     * generaCurp()
     * Función principal que genera el CURP.
     * @param {object} param - Objeto que tiene los parámetros necesarios para poder generar el curp,
     * @param boolean search - La clave omonima y digito verificador como guiones bajos,
     * Las propiedasdes del objeto param son:
     * @param {string} nombre - Nombre(s).
     * @param {string} apellido_paterno - Apellido materno.
     * @param {string} apellido_materno - Apellido materno.
     * En caso de haber conjunciones en los apellidos, estas deben ir aqui.
     * @param {string} sexo - Sexo. H para hombre, M para mujer.
     * @param {string} estado - Estado, usando las abreviaturas oficiales.
     * @param {array} fecha_nacimiento - Arreglo con [ día, mes, año ], cada uno como numero.
     * @param {string} [homonimia] - Opcional. Valor usado para evitar repeticiones, es asignado por gobernación.
     * Por default es 0 si la fecha de nacimiento es menor o igual a 1999, o A, si es igual o mayor a 2000.
     */
var getCURP = function (param, search) {
    /**
     * filtraInconvenientes()
     * Filtra palabras altisonantes en los primeros 4 caracteres del CURP
     * @param {string} str - Los primeros 4 caracteres del CURP
     */
    function filtraInconvenientes(str) {
        var inconvenientes = ['BACA', 'LOCO', 'BUEI', 'BUEY', 'MAME', 'CACA', 'MAMO',
            'CACO', 'MEAR', 'CAGA', 'MEAS', 'CAGO', 'MEON', 'CAKA', 'MIAR', 'CAKO', 'MION',
            'COGE', 'MOCO', 'COGI', 'MOKO', 'COJA', 'MULA', 'COJE', 'MULO', 'COJI', 'NACA',
            'COJO', 'NACO', 'COLA', 'PEDA', 'CULO', 'PEDO', 'FALO', 'PENE', 'FETO', 'PIPI',
            'GETA', 'PITO', 'GUEI', 'POPO', 'GUEY', 'PUTA', 'JETA', 'PUTO', 'JOTO', 'QULO',
            'KACA', 'RATA', 'KACO', 'ROBA', 'KAGA', 'ROBE', 'KAGO', 'ROBO', 'KAKA', 'RUIN',
            'KAKO', 'SENO', 'KOGE', 'TETA', 'KOGI', 'VACA', 'KOJA', 'VAGA', 'KOJE', 'VAGO',
            'KOJI', 'VAKA', 'KOJO', 'VUEI', 'KOLA', 'VUEY', 'KULO', 'WUEI', 'LILO', 'WUEY',
            'LOCA'];

        if (inconvenientes.indexOf(str) > -1) {
            str = str.replace(/^(\w)\w/, '$1X');
        }
        return str;
    }

    /**
     * ajustaCompuesto()
     * Cuando el nombre o los apellidos son compuestos y tienen
     * proposiciones, contracciones o conjunciones, se deben eliminar esas palabras
     * a la hora de calcular el CURP.
     * @param {string} str - String donde se eliminarán las partes que lo hacen compuesto
     */
    function ajustaCompuesto(str) {
        var compuestos = [/\bDA\b/, /\bDAS\b/, /\bDE\b/, /\bDEL\b/, /\bDER\b/, /\bDI\b/,
            /\bDIE\b/, /\bDD\b/, /\bEL\b/, /\bLA\b/, /\bLOS\b/, /\bLAS\b/, /\bLE\b/,
            /\bLES\b/, /\bMAC\b/, /\bMC\b/, /\bVAN\b/, /\bVON\b/, /\bY\b/];

        compuestos.forEach(function (compuesto) {
            if (compuesto.test(str)) {
                str = str.replace(compuesto, '');
            }
        });

        return str;
    }

    /**
     * zeropad()
     * Rellena con ceros un string, para que quede de un ancho determinado.
     * @param {number} ancho - Ancho deseado.
     * @param {number} num - Numero que sera procesado.
     */
    function zeropad(ancho, num) {
        var pad = Array.apply(0, Array.call(0, ancho)).map(function () {
            return 0;
        }).join('');

        return (pad + num).replace(new RegExp('^.*([0-9]{' + ancho + '})$'), '$1');
    }

    var pad = zeropad.bind(null, 2);

    /**
     * primerConsonante()
     * Saca la primer consonante interna del string, y la devuelve.
     * Si no hay una consonante interna, devuelve X.
     * @param {string} str - String del cual se va a sacar la primer consonante.
     */
    function primerConsonante(str) {
        str = str.trim().substring(1).replace(/[AEIOU]/ig, '').substring(0, 1);
        return (str === '') ? 'X' : str;
    }

    /**
     * filtraCaracteres()
     * Filtra convirtiendo todos los caracteres no alfabeticos a X.
     * @param {string} str - String el cual sera convertido.
     */
    function filtraCaracteres(str) {
        return str.toUpperCase().replace(/[\d_\-\.\/\\,]/g, 'X');
    }

    /**
     * estadoValido()
     * Valida si el estado esta en la lista de estados, de acuerdo a la RENAPO.
     * @param {string} str - String con el estado.
     */
    function estadoValido(str) {
        var estado = ['AS', 'BC', 'BS', 'CC', 'CS', 'CH', 'CL', 'CM', 'DF', 'DG',
            'GT', 'GR', 'HG', 'JC', 'MC', 'MN', 'MS', 'NT', 'NL', 'OC', 'PL', 'QT',
            'QR', 'SP', 'SL', 'SR', 'TC', 'TS', 'TL', 'VZ', 'YN', 'ZS', 'NE'];

        return (estado.indexOf(str.toUpperCase()) > -1);
    }

    /**
     * normalizaString()
     * Elimina los acentos, eñes y diéresis que pudiera tener el nombre.
     * @param {string} str - String con el nombre o los apellidos.
     */
    function normalizaString(str) {
        var origen, destino, salida;
        origen = ['Ã', 'À', 'Á', 'Ä', 'Â', 'È', 'É', 'Ë', 'Ê', 'Ì', 'Í', 'Ï', 'Î',
            'Ò', 'Ó', 'Ö', 'Ô', 'Ù', 'Ú', 'Ü', 'Û', 'ã', 'à', 'á', 'ä', 'â',
            'è', 'é', 'ë', 'ê', 'ì', 'í', 'ï', 'î', 'ò', 'ó', 'ö', 'ô', 'ù',
            'ú', 'ü', 'û', 'Ñ', 'ñ', 'Ç', 'ç'];
        destino = ['A', 'A', 'A', 'A', 'A', 'E', 'E', 'E', 'E', 'I', 'I', 'I', 'I',
            'O', 'O', 'O', 'O', 'U', 'U', 'U', 'U', 'a', 'a', 'a', 'a', 'a',
            'e', 'e', 'e', 'e', 'i', 'i', 'i', 'i', 'o', 'o', 'o', 'o', 'u',
            'u', 'u', 'u', 'n', 'n', 'c', 'c'];
        str = str.split('');
        salida = str.map(function (char) {
            var pos = origen.indexOf(char);
            return (pos > -1) ? destino[pos] : char;
        });

        return salida.join('');
    }

    /**
     * agregaDigitoVerificador()
     * Agrega el dígito que se usa para validar el CURP.
     * @param {string} curp_str - String que contiene los primeros 17 caracteres del CURP.
     */
    function agregaDigitoVerificador(curp_str) {
        //console.log("validador de "+curp_str);
        // Convierte el CURP en un arreglo
        var curp, caracteres, curpNumerico, suma, digito;

        curp = curp_str.substring(0, 17).toUpperCase().split('');
        caracteres = [
            '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E',
            'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'Ñ', 'O', 'P', 'Q', 'R', 'S',
            'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
        ];
        // Convierte el curp a un arreglo de números, usando la posición de cada
        // carácter, dentro del arreglo `caracteres`.
        curpNumerico = curp.map(function (caracter) {
            return caracteres.indexOf(caracter);
        });
        suma = curpNumerico.reduce(function (prev, valor, indice) {
            return prev + (valor * (18 - indice));
        }, 0);
        digito = (10 - (suma % 10));
        if (digito === 10) {
            digito = 0;
        }
        return curp_str + digito;
    }

    var inicial_nombre, vocal_apellido, posicion_1_4, posicion_14_16, curp;
    if (!estadoValido(param.estado || '__')) {
        param.estado = '__';
    }
    param.nombre = ajustaCompuesto(normalizaString(param.nombre.toUpperCase())).trim();
    param.apellido_paterno = ajustaCompuesto(normalizaString(param.apellido_paterno.toUpperCase())).trim();
    param.apellido_materno = ajustaCompuesto(normalizaString(param.apellido_materno.toUpperCase())).trim();
    // La inicial del primer nombre, o, si tiene mas de 1 nombre Y el primer
    // nombre es uno de la lista de nombres comunes, la inicial del segundo nombre
    inicial_nombre = (function (nombre) {
        var comunes, nombres, primerNombreEsComun;
        comunes = ['MARIA', 'MA', 'MA.', 'JOSE', 'J', 'J.'];
        nombres = nombre.toUpperCase().trim().split(/\s+/);
        primerNombreEsComun = (nombres.length > 1 && comunes.indexOf(nombres[0]) > -1);

        if (primerNombreEsComun) {
            return nombres[1].substring(0, 1);
        }
        if (!primerNombreEsComun) {
            return nombres[0].substring(0, 1);
        }
    }(param.nombre));
    vocal_apellido = param.apellido_paterno.trim().substring(1).replace(/[^AEIOU]/g, '').substring(0, 1);
    vocal_apellido = (vocal_apellido === '') ? 'X' : vocal_apellido;
    posicion_1_4 = [
        param.apellido_paterno.substring(0, 1),
        vocal_apellido,
        param.apellido_materno.substring(0, 1),
        inicial_nombre
    ].join('');
    posicion_1_4 = filtraInconvenientes(filtraCaracteres(posicion_1_4));
    posicion_14_16 = [
        primerConsonante(param.apellido_paterno),
        primerConsonante(param.apellido_materno),
        primerConsonante(param.nombre)
    ].join('');
    

    param.sexo = param.sexo || '_';
    curp = [
        posicion_1_4,
        param.fecha_nacimiento[2].substring(2, 4),
        param.fecha_nacimiento[1],        
        param.fecha_nacimiento[0],
        param.sexo.toUpperCase(),
        param.estado.toUpperCase(),
        posicion_14_16
    ];
    var fe = param.fecha_nacimiento[0] + "-" + param.fecha_nacimiento[1] + "-" + param.fecha_nacimiento[2];
    fe = new Date();
    curp.push(param.homonimia || ((fe || new Date()).getYear() > 1999 ? 'A' : 0));
    return agregaDigitoVerificador(curp.join(''));
};

function calculaRFC() {
    crfc = true;
    function quitaArticulos(palabra) {
        return palabra.replace("DEL ", "").replace("LAS ", "").replace("DE ",
            "").replace("LA ", "").replace("Y ", "").replace("A ", "");
    }
    function esVocal(letra) {
        if (letra == 'A' || letra == 'E' || letra == 'I' || letra == 'O'
            || letra == 'U' || letra == 'a' || letra == 'e' || letra == 'i'
            || letra == 'o' || letra == 'u')
            return true;
        else
            return false;
    }
    nombre = $("#nombre").val().toUpperCase();
    apellidoPaterno = $("#apa").val().toUpperCase();
    apellidoMaterno = $("#ama").val().toUpperCase();
    fecha = $("#fnac").val();
    fecha = formatDate(fecha);
    var rfc = "";
    apellidoPaterno = quitaArticulos(apellidoPaterno);
    apellidoMaterno = quitaArticulos(apellidoMaterno);
    rfc += apellidoPaterno.substr(0, 1);
    var l = apellidoPaterno.length;
    var c;
    for (i = 0; i < l; i++) {
        c = apellidoPaterno.charAt(i);
        if (esVocal(c)) {
            rfc += c;
            break;
        }
    }
    if (apellidoMaterno != "")
        rfc += apellidoMaterno.substr(0, 1);
    else
        rfc += "X";
    rfc += nombre.substr(0, 1);
    rfc += fecha.substr(8, 10);
    rfc += fecha.substr(3, 5).substr(0, 2);
    rfc += fecha.substr(0, 2);
    $("#rfc").val(rfc);
}
function faltaCampo(id) {
    if (!$("#" + id).hasClass("is-invalid"))
        $("#" + id).addClass("is-invalid");
}
function validateEmail(email) {
    var re = /^(([^<>()\[\]\\.,;:\s@@"]+(\.[^<>()\[\]\\.,;:\s@@"]+)*)|(".+"))@@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
    return re.test(String(email).toLowerCase());
}

function curpValida(curp) {
    var re = /^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$/,
        validado = curp.match(re);

    if (!validado)  //Coincide con el formato general?
        return false;

    function digitoVerificador(curp17) {
        var diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ",
            lngSuma = 0.0,
            lngDigito = 0.0;
        for (var i = 0; i < 17; i++)
            lngSuma = lngSuma + diccionario.indexOf(curp17.charAt(i)) * (18 - i);
        lngDigito = 10 - lngSuma % 10;
        if (lngDigito == 10) return 0;
        return lngDigito;
    }

    if (validado[2] != digitoVerificador(validado[1]))
        return false;

    return true; //Validado
}

function validateRFC(rfc) {

    var patternPM = "^(([A-ZÑ&]{3})([0-9]{2})([0][13578]|[1][02])(([0][1-9]|[12][\\d])|[3][01])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{3})([0-9]{2})([0][13456789]|[1][012])(([0][1-9]|[12][\\d])|[3][0])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{3})([02468][048]|[13579][26])[0][2]([0][1-9]|[12][\\d])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{3})([0-9]{2})[0][2]([0][1-9]|[1][0-9]|[2][0-8])([A-Z0-9]{3}))$";
    var patternPF = "^(([A-ZÑ&]{4})([0-9]{2})([0][13578]|[1][02])(([0][1-9]|[12][\\d])|[3][01])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{4})([0-9]{2})([0][13456789]|[1][012])(([0][1-9]|[12][\\d])|[3][0])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{4})([02468][048]|[13579][26])[0][2]([0][1-9]|[12][\\d])([A-Z0-9]{3}))|" +
        "(([A-ZÑ&]{4})([0-9]{2})[0][2]([0][1-9]|[1][0-9]|[2][0-8])([A-Z0-9]{3}))$";

    if (rfc.match(patternPM) || rfc.match(patternPF)) {
        return true;
    } else {
        //alert("La estructura de la clave de RFC es incorrecta.");
        return false;
    }
}
function checkfile(sender, id) {
    me = 0;
    var validExts = new Array(".jpg", ".tif", ".jpeg", ".gif", ".png", ".pdf", ".zip", ".rar", ".7zip", ".xlsx",".csv");
    var fileExt = sender.value;
    fileExt = fileExt.substring(fileExt.lastIndexOf('.')).toLowerCase();
    if (fileExt == "") {
        
        $("#" + id).val("");
        return false;
    }else
    if (validExts.indexOf(fileExt) < 0) {
        alert("Archivo seleccionado invalido, solo se permiten archivos de tipo " +
            validExts.toString() + "");
        $("#" + id).val("");
        return false;
    }
    else {
        modFile = 1;
        /*var FileSize = sender.files[0].size / 1024 / 1024; // in MB
        if (FileSize > 16) {
            alert('El archivo excede el limite permitido de 16 MB');
            $("#" + div).val('')
            return false;
        } else {
            $("#" + id + "-c").show();
            return true;
        }*/
        return true;

    }
}

