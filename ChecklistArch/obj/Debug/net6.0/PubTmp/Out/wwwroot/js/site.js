// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(document).ready(function () {

    getDatatable('#myTable')



})

function getDatatable(id) {
    $(id).DataTable({
        "ordering": true,
        "paging": true,
        "searching": true,
        "oLanguage": {
            "sEmptyTable": "Nenhum registro encontrado na tabela",
            "sInfo": "Mostrar _START_ até _END_ de _TOTAL_ registros",
            "sInfoEmpty": "Mostrar 0 até 0 de 0 Registros",
            "sInfoFiltered": "(Filtrar de _MAX_ total registros)",
            "sInfoPostFix": "",
            "sInfoThousands": ".",
            "sLengthMenu": "Mostrar _MENU_ registros por pagina",
            "sLoadingRecords": "Carregando...",
            "sProcessing": "Processando...",
            "sZeroRecords": "Nenhum registro encontrado",
            "sSearch": "Pesquisar",
            "oPaginate": {
                "sNext": "Proximo",
                "sPrevious": "Anterior",
                "sFirst": "Primeiro",
                "sLast": "Ultimo"
            },
            "oAria": {
                "sSortAscending": ": Ordenar colunas de forma ascendente",
                "sSortDescending": ": Ordenar colunas de forma descendente"
            }
        }
    });

}



/*==========================================================Line===================================================================================================*/


$('.btn-cadas-line').click(function () {
    var line = $("#line").val();


    $.ajax({
        type: 'GET',
        url: '/Line/CadastrarLine/',

        success: function (data) {
            $('#cadastroLine').html(data);
            $('#modalLine').modal('show');
        }
    });



})



function AtivaLine() {

    var area = $("#line").val();
    if (area != "") {

        var btn = document.getElementById("btn-line").disabled = false;
    }
    else {
        var btn = document.getElementById("btn-line").disabled = true;
    }
}


$('.btn-edit-line').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/Line/EditLine/' + id,
        success: function (result) {

            $('#editLine').html(result)
            $('#modalEdit-line').modal('show');
        }
    });
})


$('.btn-delete-line').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/Line/DeleteLine/' + id,
        success: function (result) {

            $('#DeleteLine').html(result)
            $('#modalDelete-line').modal('show');
        }
    });
})

/*==========================================================Partnumber===================================================================================================*/


$('.btn-cadas-partnumber').click(function () {
    var line = $("#partnumber").val();


    $.ajax({
        type: 'GET',
        url: '/PartNumber/CadastrarPartnumber/',

        success: function (data) {
            $('#cadastropartnumber').html(data);
            $('#modalpartnumber').modal('show');
        }
    });



})



function AtivaPartnumber() {

    var area = $("#partnumber").val();
    if (area != "") {

        var btn = document.getElementById("btn-partnumber").disabled = false;
    }
    else {
        var btn = document.getElementById("btn-partnumber").disabled = true;
    }
}


$('.btn-edit-partnumber').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/PartNumber/EditPartnumber/' + id,
        success: function (result) {

            $('#editpartnumber').html(result)
            $('#modalEdit-partnumber').modal('show');
        }
    });
})

/*        ======================================================================EquipamentRegistrationCrud==============================================================================*/

$('.btn-cadastro-merge').click(function () {



    $.ajax({
        type: 'GET',
        url: '/ChecklistArch/CadastrarCheck/',

        success: function (data) {
            $('#cadastroMerge').html(data);
            $('#modalcheck').modal('show');
        }
    });



})



$('.btn-edit-check').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/ChecklistArch/EditCheck/' + id,
        success: function (result) {

            $('#editcheck').html(result)
            $('#modalEditcheck').modal('show');
        }
    });
})


$('.btn-outline-secondary').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/ChecklistArch/GetImage/' + id,
        success: function (result) {

            $('#img').html(result)
            $('#modalImg').modal('show');
        }
    });
})

//=============================================== Imagens=============================================================================================
$('.btn-img').click(function () {



    $.ajax({
        type: 'GET',
        url: '/Imagem/Creater/',

        success: function (data) {
            $('#create').html(data);
            $('#modalCreate').modal('show');
        }
    });



})

$('.btn-img-img').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/Imagem/GetImage2/' + id,

        success: function (data) {
            $('#createM').html(data);
            $('#modalCreateM').modal('show');
        }
    });
})

$('.btn-delete').click(function () {
    var id = $(this).attr('id')

    $.ajax({
        type: 'GET',
        url: '/Imagem/DeleteImage/' + id,
        success: function (result) {

            $('#DeleteImage').html(result)
            $('#modalDelete').modal('show');
        }
    });
})

