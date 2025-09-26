var dataGral = "";

$(document).ready(function () {
    consultarTienda();
});

function consultarTienda() {
    $.ajax({
        url: urlConsultarAllTienda,
        type: 'GET',
        success: function (data) {
            console.log("This is", data);

            // destruir datatable anterior si ya existe
            if ($.fn.DataTable.isDataTable('#tablaTienda')) {
                $('#tablaTienda').DataTable().clear().destroy();
            }

            // inicializar DataTable con lo datos nuevos
            $('#tablaTienda').DataTable({
                data: data,
                columns: [
                    { data: 'name' },
                    {
                        data: 'price',
                        render: function (data) {
                            return `$${data.toFixed(2)}`
                        }
                    },
                    { data: 'stock' },
                    {
                        data: 'status',
                        render: function (data) {
                            return data ? 'Activo' : 'Inactivo'
                        }
                    },
                    {
                        data: 'id',
                        render: function (data) {
                            return `
                                <button class="btn btn-warning btn-sm" onclick="editar(${data})">Editar</button>
                                <button class="btn btn-danger btn-sm" onclick="eliminar(${data})">Eliminar</button>
                            `;
                        }
                    }
                ],
                lenguage: {
                    url: "//cdn.datatables.net/plug-ins/1.13.4/i18n/es-MX.json"

                }

            });
        },
        error: function () {
            Swal.fire("Error", "No se pudo consultar la lista de tienda", "error");
        }
    });
}