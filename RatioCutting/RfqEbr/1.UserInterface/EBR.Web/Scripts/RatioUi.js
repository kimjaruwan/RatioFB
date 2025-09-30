var app = angular.module('myApp', []);
app.controller('MainCtrls', function ($scope, $http, $timeout, $compile, $window) {



    $scope.planningRequests = [];
    $scope.orderList = [];
    $scope.poTempList = [];
    $scope.materials = [];
    $scope.poLogs = [];

    $scope.materialsAllSelected = false; // ควบคุม checkbox ด้านบน
    $scope.missingSupplierList = [];

    //From Order
    $scope.materialList = [];

    $scope.selectedOrder = "";

    $scope.selectedRow = null;
    $scope.UserEmpNo = "";
    $scope.supplierLeadTimeList = [];

    $scope.showOrderPur = [];
    $scope.showLot = [];

    $scope.selectedOrderReqRow = null;
    $scope.selectedLotRow = null;
    $scope.orderList = [];

    function getQueryParam(param) {
        const urlParams = new URLSearchParams(window.location.search);
        return urlParams.get(param);
    }
    // ✅ ดึงค่า EmpNo ทันทีเมื่อโหลด Controller
    /*$scope.UserEmpNo = getQueryParam("EmpNo");*/
  
    function updateSelectAllPOHeader(scope) {
        const allChecked = scope.poTempList.length > 0 &&
            scope.poTempList.every(item => item.Checked == 1);
        $('#selectAllPO').prop('checked', allChecked);
    }


 
    $scope.GetPlanningRequestList = function (EmpNo) {
        $http.post(window.baseUrl + 'Home/GetPlanningRequest', {}).then(function (res) {
            $scope.planningRequests = res.data;
            console.log($scope.planningRequests);

            $timeout(function () {
                const tableId = '#planningTable';

                if ($.fn.DataTable.isDataTable(tableId)) {
                    $(tableId).DataTable().destroy();
                }

                const dt = $(tableId).DataTable({
                    data: $scope.planningRequests,
                    columns: [
                        {
                            data: null,
                            render: function (data, type, row, meta) {
                                return meta.row + 1;
                            },
                            className: 'text-center'
                        },
                        { data: 'PlanningNo' },
                        {
                            data: 'PlanningDate',
                            render: {
                                display: function (data) {
                                    if (!data) return '';
                                    return new Date(data).toLocaleDateString('th-TH'); // แสดงเป็นไทย
                                },
                                sort: function (data) {
                                    return new Date(data); // ใช้ค่า Date object จริงในการเรียง
                                }
                            },
                            className: 'text-center'
                        },
                        {
                            data: 'ShipDate',
                            render: {
                                display: function (data) {
                                    if (!data) return '';
                                    return new Date(data).toLocaleDateString('th-TH');
                                },
                                sort: function (data) {
                                    return new Date(data);
                                }
                            },
                            className: 'text-center'
                        },
                        { data: 'ProgramCode' },
                        { data: 'Customer' },
                        { data: 'Season' },
                        {
                            data: 'StatusPlanningNo',
                            render: function (data) {
                                const val = data?.trim() || '';
                                if (!val) return '';

                                let displayText = val;
                                let cls = 'bg-secondary bg-opacity-10 text-secondary';

                                if (val === 'Closed') {
                                    displayText = 'Planning Cfm';
                                    cls = 'bg-success bg-success-subtle text-success';
                                } else if (val === 'Cancelled') {
                                    displayText = 'Cancelled';
                                    cls = 'bg-danger bg-danger-subtle text-danger';
                                }

                                return `<div class="d-flex ${cls} justify-content-center align-items-center rounded-pill w-100"><strong>${displayText}</strong></div>`;
                            },
                            className: 'text-center align-middle'
                        },
                        {
                            data: 'CountPONo',
                            render: function (data, type, row) {
                                const text = data || '0/0 POs';
                                const match = text.match(/^(\d+)\s*\/\s*(\d+)/);
                                let cls = 'bg-danger bg-danger-subtle text-danger';
                                let justify = 'justify-content-center';

                                if (match) {
                                    const done = parseInt(match[1], 10);
                                    const total = parseInt(match[2], 10);
                                    if (done === total) {
                                        cls = 'bg-success bg-success-subtle text-success';
                                    }
                                }

                                return `<div class="d-flex ${cls} ${justify} align-items-center gap-1 rounded-pill w-100"><strong>${text}</strong></div>`;
                            },
                            className: 'text-center align-middle'
                        }
                    ],
                    rowCallback: function (row, data, index) {
                        if ($scope.selectedRequest && $scope.selectedRequest.PlanningNo === data.PlanningNo) {
                            $(row).addClass('table-active');
                        }
                    },
                    pageLength: 10,
                    autoWidth: false,
                    responsive: true,
                    destroy: true,
                    language: {
                        search: '🔍 Search:',
                        lengthMenu: 'Show _MENU_ entries',
                        emptyTable: 'No planning requests found.',
                        paginate: {
                            previous: 'Previous',
                            next: 'Next'
                        }
                    }
                });

                // ✅ CLICK แถว
                $(tableId + ' tbody').on('click', 'tr', function () {
                    const rowData = dt.row(this).data();
                    $scope.selectedRequest = rowData;
                    $scope.$apply();

                    // ✅ Highlight
                    $(tableId + ' tbody tr').removeClass('table-active');
                    $(this).addClass('table-active');



                    // ✅ Reset dropdown filter 
                    $('#filterPOType').val('ALL').trigger('change');





                    // ✅ Call other methods
                    $scope.selectRequest(rowData);
                    $scope.GetOrder(rowData.PlanningNo);
                    $scope.GetPOTemp(rowData.PlanningNo);

                    // ✅ Enable/Disable ปุ่ม Generate PO
                    //const btn = document.getElementById("btnGeneratePO");
                    //if (btn) {
                    //    const status = (rowData.StatusPlanningNo || '').trim();
                    //    if (status === '') {
                    //        btn.setAttribute('disabled', true);
                    //        btn.classList.add('disabled');
                    //    } else {
                    //        btn.removeAttribute('disabled');
                    //        btn.classList.remove('disabled');
                    //    }
                    //}
                });

                // ✅ ตรวจสอบและผูก event คลิกให้ปุ่ม (ครั้งเดียว)
                const btn = document.getElementById("btnGeneratePO");
                if (btn) {
                    btn.addEventListener("click", function () {
                        console.log("✅ Generate PO Clicked");
                    });
                } else {
                    console.warn("❌ ไม่พบปุ่ม #btnGeneratePO");
                }

            }, 0); // End timeout
        });
    };

    $scope.GetMatr = function (suppList, planningNo) {
        if (!planningNo) {
            console.warn("⚠️ กรุณาระบุ Planning No ก่อนเรียกข้อมูล Material");
            return;
        }

        $http.post(window.baseUrl + 'Home/GetMatrPlanningNo', {
            planningNo: planningNo,
            supp: suppList
        }).then(function (response) {
            $scope.materials = response.data;


            // ถ้า( PoQty = 0 หรือ มากกว่า 0 ) และ PONo ='' และ FreeQty > 0 ให้ขึ้นว่า Please Job Alc. ในcolumn นั้น
            // ✅ Set ค่า Checked = 1 ทุกแถว
            /* $scope.materials.forEach(mat => mat.Checked = 1);*/


            //console.log("📦 Material list loaded:", $scope.materials);

            $timeout(function () {
                const $table = $('#materialTable');

                if ($.fn.DataTable.isDataTable($table)) {
                    $table.DataTable().destroy();
                }

                // ✅ เก็บ instance ของ DataTable
                const dt = $table.DataTable({
                    /* autoWidth: false,*/
                    autoWidth: false,
                    responsive: true,
                    destroy: true,
                    data: $scope.materials,
                    columns: [
                        {
                            data: null,
                            title: '#',
                            render: function (data, type, row, meta) {
                                return meta.row + 1;
                            },
                            className: 'text-center'
                        },
                        {
                            data: 'SupplierCode',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'MatrClass',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'MatrCode',
                            render: function (data, type, row, meta) {
                                const isClickable = row.MatrClass === 'FB' || row.MatrClass === 'PR';
                                const formatted = data || '';
                                const classText = isClickable ? 'text-primary cursor-pointer' : '';
                                return `<span class="${classText}">${formatted}</span>`;
                            },
                            className: 'clickable-matr-code text-start'  // ใช้ class นี้เพื่อจับคลิก cell
                        }
,
                        {
                            data: 'Color',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'Size',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'QtyUnit',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'Currency',
                            render: function (data, type, row, meta) {
                                return `<span>${data}</span>`;
                            }
                        },
                        {
                            data: 'MasterPrice',
                            width: '20px',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'ReqQty',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'RatioFB',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'PercentLoss',
                            render: $.fn.dataTable.render.number(',', '.', 2),
                            className: 'text-end'
                        },
                        {
                            data: 'AddMatrLoss',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },

                        {
                            data: 'PurQty',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'StkQty',
                            width: '20px',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'FreeQty',
                            render: function (data, type, row, meta) {
                                const formatted = $.fn.dataTable.render.number(',', '.', 4).display(data);
                                const isNonZero = parseFloat(data) !== 0;
                                const classText = isNonZero ? 'text-primary cursor-pointer' : '';
                                return `<span class="${classText}">${formatted}</span>`;
                            },
                            className: 'text-end clickable-freeqty'
                        },
                        {
                            data: 'PoQty',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end highlight-purqty'
                        },
                        //{
                        //    data: 'PONo',
                        //    render: function (data, type, row, meta) {
                        //        return `<span>${data}</span>`;
                        //    }
                        //},
                        {
                            data: 'PONo',
                            title: 'PO No',
                            render: function (data, type, row) {
                                const poQty = parseFloat(row.PoQty) || 0;
                                const freeQty = parseFloat(row.FreeQty) || 0;
                                const poNo = (data || '').trim();

                                const showJobAlc =
                                    poQty >= 0 &&
                                    poNo === '' &&
                                    freeQty > 0;

                                return showJobAlc
                                    ? `<span class="text-danger fw-bold">Please Job Alc.</span>`
                                    : poNo;
                            },
                            className: 'text-center'
                        }


                    ],
                    //destroy: true,
                    //responsive: true,
                    pageLength: 10,
                    lengthMenu: [10, 25, 50, 100],
                    language: {
                        search: '🔍 Search:',
                        emptyTable: 'No data available'
                    },
                    initComplete: function () {
                        setTimeout(() => {
                            const cardEl = document.getElementById('materialCard');
                            if (cardEl) {
                                cardEl.scrollIntoView({ behavior: 'smooth', block: 'start' });
                                console.log("✅ Scrolled to #materialCard");
                            }
                        }, 100);
                    }
                });
                // ✅ Checkbox click → update model
                $table.off('click', '.row-checkbox').on('click', '.row-checkbox', function (e) {
                    e.stopPropagation();
                    const index = $(this).data('index');
                    $scope.materials[index].Checked = this.checked ? 1 : 0;
                    $scope.$apply();
                });
                // *19072025
                //let isDragging = false;

                //$table.find('tbody')
                //    .off('mousedown', 'tr')
                //    .on('mousedown', 'tr', function () {
                //        isDragging = false;
                //    })
                //    .off('mousemove', 'tr')
                //    .on('mousemove', 'tr', function () {
                //        isDragging = true;
                //    })
                //    .off('mouseup', 'tr')
                //    .on('mouseup', 'tr', function () {
                //        if (isDragging) return; // ✅ กำลังลาก ไม่ทำอะไร

                //        const index = dt.row(this).index();
                //        if (index === undefined || index < 0) return;

                //        const row = $scope.materials[index];


                //        // ✅ ลบ focus เดิม
                //        $('#materialTable tbody tr').removeClass('table-active');

                //        // ✅ เพิ่ม focus ปัจจุบัน
                //        $(this).addClass('table-active');
                //        //20072025
                //        $scope.$apply(function () {
                //            $scope.showDetailsForRow(row); // ✅ เรียกดูรายละเอียด
                //        });

                //        /*$scope.$apply();*/
                //        dt.row(index).invalidate().draw(false);
                //    });





                //19072025

                //// ✅ Row click → toggle checkbox
                //$table.find('tbody').off('click', 'tr').on('click', 'tr', function () {
                //    const index = dt.row(this).index();
                //    if (index === undefined || index < 0) return;

                //    // ✅ ลบ focus เดิม
                //    $('#materialTable tbody tr').removeClass('table-active');

                //    // ✅ เพิ่ม focus ปัจจุบัน
                //    $(this).addClass('table-active');
                //    $scope.$apply();
                //    dt.row(index).invalidate().draw(false);
                //    /* updateSelectAllMaterialHeader($scope);*/
                //});

                //19072025

                // ✅ Select All checkbox
                //$('#selectAll').off('click').on('click', function () {
                //    const isChecked = $(this).prop('checked');
                //    $scope.materials.forEach((mat, i) => {
                //        mat.Checked = isChecked ? 1 : 0;
                //    });
                //    $scope.$apply();
                //    dt.rows().invalidate().draw(false);
                //});


                // TEST 29072025
                //$table.find('tbody').off('click', 'td.clickable-matr-code').on('click', 'td.clickable-matr-code', function () {
                //    const cell = dt.cell(this);
                //    const rowIndex = cell.index().row;
                //    const rowData = $scope.materials[rowIndex];

                //    if (!rowData) return;

                //    const allowed = rowData.MatrClass === 'FB' || rowData.MatrClass === 'PR';
                //    if (!allowed) return;

                //    // ✅ เรียก Modal
                //    $scope.checkAndOpenLeadTimeModal(rowIndex);
                //    $scope.$apply();
                //});

                $table.find('tbody').off('click', 'td.clickable-matr-code').on('click', 'td.clickable-matr-code', function () {
                    const cell = dt.cell(this);
                    const rowIndex = cell.index().row;
                    const rowData = $scope.materials[rowIndex];

                    if (!rowData) return;

                    const allowed = rowData.MatrClass === 'FB' || rowData.MatrClass === 'PR';
                    if (!allowed) return;

                    const requestData = {
                        CompanyCode: 'YPT', // ปรับตามระบบ
                        SupplierCode: rowData.SupplierCode,
                        MatrClass: rowData.MatrClass,
                        MatrCode: rowData.MatrCode
                    };

                    $http.post(window.baseUrl + 'Home/GetSupplierLeadTimeList', requestData)
                        .then(function (res) {
                            const result = res.data || [];

                            const found = result.find(item =>
                                item.SupplierCode === rowData.SupplierCode &&
                                item.MatrClass === rowData.MatrClass &&
                                item.MatrCode === rowData.MatrCode
                            );

                            if (found) {
                                // ✅ มีข้อมูล → เปิด Modal แก้ไข
                                $scope.openEditLeadTimeModal(found);
                            } else {
                                // ➕ ไม่มีข้อมูล → เปิด Modal เพิ่มใหม่ พร้อมส่งค่าหลักเข้า
                                $scope.leadTime = {
                                    SupplierCode: rowData.SupplierCode || '',
                                    SupplierName: rowData.SupplierName || '',
                                    CountryCode: rowData.CountryCode || '',
                                    MatrClass: rowData.MatrClass || '',
                                    MatrCode: rowData.MatrCode || '',
                                    Season: rowData.Season || '',
                                    LT_FabricDays: 0,
                                    ClearanceDays: 4,
                                    RatioDays: 3,
                                    TransitDays: 0
                                };

                                const modalEl = document.getElementById('modalAddLeadTime');
                                if (modalEl) {
                                    const modal = new bootstrap.Modal(modalEl);
                                    modal.show();
                                } else {
                                    console.warn("❌ modalAddLeadTime ยังไม่ถูกโหลด");
                                }
                            }

                            $scope.$apply();
                        })
                        .catch(function (err) {
                            console.error("❌ ไม่สามารถโหลด LeadTime ได้:", err);
                        });
                });





                // ✅ ดักคลิกทั้ง cell ของ FreeQty
                $table.find('tbody').off('click', 'td.clickable-freeqty').on('click', 'td.clickable-freeqty', function () {
                    const cell = dt.cell(this);
                    const rowIndex = cell.index().row;
                    const rowData = $scope.materials[rowIndex];
                    if (!rowData) return;

                    // ✅ เรียกฟังก์ชันที่ต้องการ
                    $scope.clickFreeQty(rowIndex);
                    $scope.$apply();
                });


            }, 300);

        }, function (error) {
            console.error("❌ เกิดข้อผิดพลาดขณะโหลด Material:", error);
        });
    };
    $scope.GetOrder = function (planningNo) {
        if (!planningNo) {
            console.warn("⚠️ กรุณาระบุ Planning No ก่อนดึง Order");
            return;
        }

        $http.post(window.baseUrl + 'Home/GetOrderPlanningNo', {
            planningNo: planningNo
        }).then(function (response) {
            $scope.orderList = response.data;
            console.log("📦 Order list loaded:", $scope.orderList);
            $timeout(function () {
                const table = $('#orderTable');

                if ($.fn.DataTable.isDataTable(table)) {
                    table.DataTable().destroy();
                }

                table.DataTable({
                    data: $scope.orderList,
                    columns: [
                        {
                            data: null,
                            title: '#',
                            render: function (data, type, row, meta) {
                                return meta.row + 1;
                            },
                            className: 'text-center'
                        },
                        { data: 'OrderNo', title: 'Order No' },
                        {
                            data: 'Shipdate',
                            title: 'Ship Date',
                            render: function (data) {
                                if (!data || data === '0001-01-01T00:00:00') return '-';
                                const d = new Date(data);
                                return isNaN(d.getTime()) ? '-' : d.toLocaleDateString('th-TH');
                            },
                            className: 'text-center'
                        },
                        { data: 'Shipdest', title: 'Ship Destination' },
                        {
                            data: 'ActualQty',
                            title: 'Qty',
                            className: 'text-end'
                        },
                        {
                            data: 'MatrCfm',
                            title: 'Material Confirm',
                            render: function (data) {
                                const text = data || '0/0';
                                const match = text.match(/^(\d+)\s*\/\s*(\d+)/);
                                let cls = 'bg-danger bg-danger-subtle text-danger';
                                if (match) {
                                    const done = parseInt(match[1], 10);
                                    const total = parseInt(match[2], 10);
                                    if (done === total) {
                                        cls = 'bg-success bg-success-subtle text-success';
                                    }
                                }
                                return `<div class="d-flex ${cls} justify-content-center align-items-center gap-1 rounded-pill w-100 py-1"><strong>${text}</strong></div>`;
                            },
                            className: 'text-center align-middle'
                        },
                        {
                            data: 'CutDate',
                            title: 'Cut Date',
                            render: function (data) {
                                if (!data || data === '0001-01-01T00:00:00') return '-';
                                const d = new Date(data);
                                return isNaN(d.getTime()) ? '-' : d.toLocaleDateString('th-TH');
                            },
                            className: 'text-center'
                        },
                        {
                            data: 'PrintDate',
                            title: 'Print Date',
                            render: function (data) {
                                if (!data || data === '0001-01-01T00:00:00') return '-';
                                const d = new Date(data);
                                return isNaN(d.getTime()) ? '-' : d.toLocaleDateString('th-TH');
                            },
                            className: 'text-center'
                        },
                        {
                            data: 'SewDate',
                            title: 'Sew Date',
                            render: function (data) {
                                if (!data || data === '0001-01-01T00:00:00') return '-';
                                const d = new Date(data);
                                return isNaN(d.getTime()) ? '-' : d.toLocaleDateString('th-TH');
                            },
                            className: 'text-center'
                        },
                    ],
                    pageLength: 10,
                    lengthMenu: [10, 25, 50, 100],
                    language: {
                        search: '🔍 Search:',
                        emptyTable: 'ไม่พบข้อมูล Order ใน Planning นี้'
                    }
                });


                // ✅ เพิ่มหลัง DataTable() เรียบร้อยแล้ว
                const dt = table.DataTable();

                table.find('tbody').off('click', 'tr').on('click', 'tr', function () {
                    // ลบคลาสที่แถวอื่น
                    table.find('tr').removeClass('table-active');

                    // ใส่คลาสให้แถวที่คลิก
                    $(this).addClass('table-active');


                    //const data = dt.row(this).data();
                    //$scope.selectedOrder = row.OrderNo;

                    const row = table.DataTable().row(this).data();
                    if (row && row.OrderNo && row.PlanningNo) {
                        $scope.showOrderMaterialDetail(row.OrderNo, row.PlanningNo);
                        $scope.$apply(); // บังคับ Angular ทำงาน
                    }


                    $scope.$apply();


                });

            }, 300);
        });
    };
    $scope.selectRequest = function (req) {
        $scope.materialsAllSelected = false;
        $scope.selectedRequest = req;
    };
    $scope.GetPOTemp = function (planningNo) {
        if (!planningNo) {
            console.warn("⚠️ กรุณาระบุ Planning No ก่อนดึงข้อมูล PO");
            return;
        }

        $http.post(window.baseUrl + 'Home/GetSuppForGenPO', {
            planningNo: planningNo
        }).then(function (response) {
            $scope.poTempList = response.data;

            // Checked = 1 ทุกแถวที่มี Supplier
            $scope.poTempList.forEach(item => {
                item.Checked = item.Supplier ? 1 : 0;
            });


            $timeout(function () {
                const table = $('#poTempTable');
                if ($.fn.DataTable.isDataTable(table)) {
                    table.DataTable().destroy();
                }

                const dt = table.DataTable({
                    data: $scope.poTempList,
                    autoWidth: false,
                    responsive: false,
                    destroy: true,
                    columns: [
                        {
                            data: 'Checked',
                            title: '<input type="checkbox" id="selectAllPO" />',
                            orderable: false,
                            className: 'text-center',
                            render: function (data, type, row, meta) {
                                const checked = data == 1;
                                const isYPTNotConfirmed = row.Supplier === 'YPT' && (row.CheckSupp === false || row.CheckSupp === 0);
                                const isOtherNotConfirmed = row.Supplier !== 'YPT' && (row.CheckSupp === false || row.CheckSupp === 0);
                                const noSupplier = !row.Supplier || String(row.Supplier).trim() === '';
                                const isDisabled = noSupplier || isYPTNotConfirmed || isOtherNotConfirmed;

                                return `<input type="checkbox" class="row-checkbox-po" data-index="${meta.row}" 
                                 ${checked && !isDisabled ? 'checked="checked"' : ''} 
                                 ${isDisabled ? 'disabled="disabled"' : ''} />`;
                            }

                        },
                        {
                            data: null, title: '#',
                            render: function (data, type, row, meta) {
                                return meta.row + 1;
                            },
                            className: 'text-center'
                        },

                        { data: 'Supplier', title: 'Supp' },
                        {
                            data: 'SupplierName',
                            title: 'Supp Name',
                            render: function (data, type, row) {
                                if (!row.Supplier || String(row.Supplier).trim() === '') {
                                    return `<div class="text-danger fw-bold fst-italic">⛔ ไม่พบข้อมูล Supplier ใน MRP
                                    <button type="button" class="btn btn-sm btn-outline-danger px-2 py-0 ms-2"
                                     ng-click="showMissingSupplierDetail('${row.PlanningNo}')"
                                    title="ดูรายการ MRP ที่ไม่มี Supplier">
                                    <i class="bi bi-search"></i>
                                    </button>
                                    </div>`;
                                }
                                return data;
                            }
                        },

                        { data: 'Contact', title: 'Contact' },
                        { data: 'PaymentTerm', title: 'PaymentTerm' },
                        { data: 'CreditDay', title: 'CreditDay' },

                        { data: 'PaymentDetail', title: 'PaymentDetail' },
                        { data: 'PriceTerm', title: 'PriceTerm' },

                        { data: 'Season', title: 'Season' },
                        { data: 'Country', title: 'Country' },

                        { data: 'Currency', title: 'Currency' },

                        { data: 'WarehouseIN', title: 'WarehouseIN' },
                        { data: 'TypePO', title: 'TypePO' },
                        { data: 'TypeImport', title: 'TypeImport' }



                    ], createdRow: function (row, data, dataIndex) {
                        $compile(angular.element(row).contents())($scope);

                        const noSupplier = !data.Supplier || String(data.Supplier).trim() === '';
                        const isSuppYPT = data.Supplier === 'YPT';
                        const notConfirmed = data.CheckSupp === false || data.CheckSupp === 0;

                        if (noSupplier) {
                            $(row).addClass('table-danger');
                            $(row).css({
                                'font-weight': 'bold',
                                'font-style': 'italic',
                                'color': '#842029',
                                'background-color': '#f8d7da',
                                'border-left': '4px solid #dc3545'
                            });
                            $(row).attr('title', '⛔ ไม่พบ Supplier จาก MRP และ Master Supplier');
                        } else if (isSuppYPT && notConfirmed) {
                            $(row).addClass('table-warning');
                            $(row).attr('title', '🏢 Supplier YPT แต่ยังไม่ได้ Confirm');
                        } else if (notConfirmed) {
                            $(row).addClass('table-warning');
                            $(row).attr('title', '⚠️ ยังไม่ได้ Confirm รายการทั้งหมดของ Supplier นี้');
                        }
                    },
                    pageLength: 10,
                    lengthMenu: [10, 25, 50, 100],
                    language: {
                        search: 'Search:',
                        emptyTable: 'No data available'
                    }

                });

                $('#poTempTable tbody tr').each(function () {
                    /*    console.log(this.className);*/
                });

                $timeout(() => {
                    updateSelectAllPOHeader($scope);
                }, 100);

                // ✅ ป้องกันการฟุ้งของคลิก checkbox
                // ✅ คลิก checkbox โดยตรง
                table.off('click', '.row-checkbox-po').on('click', '.row-checkbox-po', function (e) {
                    e.stopPropagation();
                    const index = $(this).data('index');
                    const item = $scope.poTempList[index];

                    // ⛔ ห้ามคลิกถ้า checkbox ถูก disabled
                    if ($(this).prop('disabled')) return;

                    item.Checked = this.checked ? 1 : 0;
                    $scope.$apply();

                    updateSelectAllPOHeader($scope);
                    $('#selectAll').prop('checked', false);
                    $scope.updatePOSummary();
                });

                // ✅ คลิกแถวเพื่อ toggle checkbox
                table.find('tbody').off('click', 'tr').on('click', 'tr', function () {
                    const index = dt.row(this).index();
                    const item = $scope.poTempList[index];

                    // ⛔ ห้าม toggle ถ้า checkbox disabled
                    const checkbox = $(this).find('input.row-checkbox-po');
                    if (checkbox.prop('disabled')) return;

                    item.Checked = item.Checked == 1 ? 0 : 1;
                    $scope.$apply();
                    dt.row(index).invalidate().draw(false);

                    updateSelectAllPOHeader($scope);
                    $('#selectAll').prop('checked', false);
                    $scope.handleSelectedPOs(planningNo);
                    $scope.updatePOSummary();
                });

                //23072025

                // ✅ Dropdown Filter
                $('#filterPOType').off('change').on('change', function () {
                    const selected = $(this).val();

                    $scope.poTempList.forEach((item, index) => {
                        const rowNode = dt.row(index).node();
                        const checkbox = $(rowNode).find('input.row-checkbox-po');

                        // ข้าม checkbox ที่ disabled
                        if (checkbox.prop('disabled')) return;

                        // เคลียร์ checked ทุกแถวก่อน
                        item.Checked = 0;

                        if (selected === 'ALL') {
                            item.Checked = 1; // ✅ Checked ทั้งหมด
                        } else if (selected === item.TypePO) {
                            item.Checked = 1; // ✅ Checked เฉพาะ TypePO ที่เลือก
                        }

                        //// ✅ แทรกตรงนี้ เพื่อให้ update UI ทุกกรณี
                        //checkbox.prop('checked', item.Checked === 1);


                    });

                    $scope.$apply();
                    dt.rows().invalidate().draw(false);

                    // รีเซ็ต selectAllPO ตามค่า ALL
                    $('#selectAllPO').prop('checked', selected === 'ALL');

                    //25072025
                    /*$('#selectAll').prop('checked', false);*/

                    $scope.handleSelectedPOs(planningNo);
                    $scope.updatePOSummary();
                });

                //23072025

                // ✅ Select All
                $('#selectAllPO').off('click').on('click', function () {
                    const isChecked = $(this).prop('checked');

                    $scope.poTempList.forEach((item, index) => {
                        // ดึงแถวจาก DataTables
                        const rowNode = dt.row(index).node();
                        const checkbox = $(rowNode).find('input.row-checkbox-po');

                        // ⛔ ข้ามถ้า checkbox ถูก disabled
                        if (checkbox.prop('disabled')) return;

                        item.Checked = isChecked ? 1 : 0;
                    });

                    $scope.$apply();
                    dt.rows().invalidate().draw(false);

                    $scope.handleSelectedPOs(planningNo);
                    if (!isChecked) $('#selectAll').prop('checked', false);

                    $scope.updatePOSummary();
                });

                // ✅ เรียก GetMatr สำหรับ Supplier ที่เลือก
                $scope.handleSelectedPOs(planningNo);

                $scope.updatePOSummary();

            }, 300);

            //29072025
            $scope.LoadMasterLeadTimeCountry()
            $scope.LoadMasterLeadTimeCountryCombo();
            $scope.LoadSupplierLeadTimeCombo();


        }, function (error) {
            console.error("❌ ไม่สามารถโหลดข้อมูล PO ได้:", error);
        });
    };
    // ✅ ฟังก์ชันนี้จะดึง Supplier ที่ Checked == 1 และเรียก $scope.GetMatr
    $scope.handleSelectedPOs = function (planningNo) {
        const uniqueSuppliers = new Set();
        $scope.poTempList.forEach(item => {
            if (item.Checked == 1 && item.Supplier) uniqueSuppliers.add(item.Supplier);
        });
        const suppList = Array.from(uniqueSuppliers);

        if (suppList.length > 0) {
            $scope.GetMatr(suppList, planningNo);
        } else {
            // ❌ ไม่มี supplier ที่เลือก → ล้างตาราง material
            $scope.materials = [];
            const $table = $('#materialTable');
            if ($.fn.DataTable.isDataTable($table)) {
                $table.DataTable().clear().draw();
            }
            $('#selectAll').prop('checked', false);
        }
    };
    $scope.updatePOSummary = function () {
        const uniqueSupp = new Set();

        ($scope.poTempList || []).forEach(item => {
            if (item.Checked == 1 && item.Supplier) {
                uniqueSupp.add(item.Supplier);
            }
        });

        $('#poSummaryText strong').text(uniqueSupp.size);
        $('#btnGeneratePO').prop('disabled', uniqueSupp.size === 0);
    };

    $scope.GeneratePO = function () {
        // 21072025
        if (!$scope.orderList || $scope.orderList.length === 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Cannot Generate PO',
                text: 'Order list is empty.',
                confirmButtonText: 'OK'
            });
            return;
        }

        // 🧠 ตรวจหา row ที่ CutDate หรือ SewDate ว่าง/null
        //const invalidRows = $scope.orderList.filter(orderRow => {
        //    const relatedMatRow = $scope.materials.find(mat =>
        //        mat.PlanningNo === orderRow.PlanningNo &&
        //        ((mat.MatrClass === 'FB' || mat.MatrClass === 'PR') && mat.QtyUnit?.toUpperCase() === 'PCS')
        //    );

        //    const isCutOrSewMissing =
        //        !orderRow.CutDate ||
        //        !orderRow.SewDate ||
        //        orderRow.CutDate === '0001-01-01T00:00:00' ||
        //        orderRow.SewDate === '0001-01-01T00:00:00';

        //    return isCutOrSewMissing && !relatedMatRow;
        //});

        //// ✅ ถ้ามีข้อมูลไม่ถูกต้อง ให้แจ้งเตือน
        //if (invalidRows.length > 0) {
        //    Swal.fire({
        //        icon: 'warning',
        //        title: 'Cannot Generate PO',
        //        text: 'Please specify both Cut Date and Sewing Date for all orders (except FB/PR with PCS).',
        //        confirmButtonText: 'OK'
        //    });
        //    return;
        //}


        const dateNow = new Date();

        function toIsoThaiString(date) {
            const pad = n => (n < 10 ? '0' : '') + n;

            const yyyy = date.getFullYear();
            const MM = pad(date.getMonth() + 1);
            const dd = pad(date.getDate());

            const hh = pad(date.getHours());
            const mm = pad(date.getMinutes());
            const ss = pad(date.getSeconds());
            const ms = String((date.getMilliseconds() / 1000).toFixed(3)).substring(2, 5);

            return `${yyyy}-${MM}-${dd}T${hh}:${mm}:${ss}.${ms}+07:00`;
        }


        // แปลงวันที่จากตารางให้ถูกต้อง
        const sewDates = $scope.orderList.map(row => {
            const val = row.SewDate;
            return (!val || val === '-' || val === '') ? dateNow : new Date(val);
        });

        const cutDates = $scope.orderList.map(row => {
            const val = row.CutDate;
            return (!val || val === '-' || val === '') ? dateNow : new Date(val);
        });


        // หา Min Date
        const minCutDate = new Date(Math.min(...cutDates));
        const minSewDate = new Date(Math.min(...sewDates));

        // 👉 เก็บค่าไปใช้งาน
        $scope.minCutDate = toIsoThaiString(minCutDate);
        $scope.minSewDate = toIsoThaiString(minSewDate);


        console.log("📌 Cut Date (min):", $scope.minCutDate);
        console.log("📌 Sew Date (min):", $scope.minSewDate);
     




        $scope.usedSuppliers99 = $scope.materials
            .filter(m => m.PONo && m.PONo.trim() !== "")
            .map(m => m.SupplierCode);

        $scope.usedSuppliers2 = [...new Set(
            $scope.materials
                .filter(m => !m.PONo || String(m.PONo).trim() === "")
                .map(m => m.SupplierCode)
        )];


        //Supp ที่ PO มากกว่า 0
        $scope.usedSuppliers = [...new Set(
            $scope.materials
                .filter(m =>
                    (!m.PONo || String(m.PONo).trim() === "") &&
                    m.PoQty > 0
                )
                .map(m => m.SupplierCode)
        )];

       

      



        //21072025
         /*✅ ตรวจสอบ RatioFB สำหรับกรณี 'FB' หรือ 'PR' แต่หน่วยไม่ใช่ 'PCS'*/
        const invalidRatioRows = $scope.materials.filter(row =>
            (row.MatrClass === 'FB' || row.MatrClass === 'PR') &&
            row.QtyUnit !== 'PCS' &&
            (!row.RatioFB || row.RatioFB === 0)
        );


        const uniqueRows = invalidRatioRows.filter((row, index, self) =>
            index === self.findIndex(r =>
                r.PlanningNo === row.PlanningNo &&
                r.MatrClass === row.MatrClass &&
                r.MatrCode === row.MatrCode
            )
        );

        //แจ้งเตือน Ratio

    //    if (invalidRatioRows.length > 0) {
    //        const listText = `
    //    <table class="table table-bordered table-sm" style="width: 100%; text-align: left;">
    //        <thead>
    //            <tr>
    //                <th>PlanningNo</th>
    //                <th>MatrClass</th>
    //                <th>MatrCode</th>
    //            </tr>
    //        </thead>
    //        <tbody>
                
    //            ${uniqueRows.map(row => `
    //            <tr>
    //                <td>${row.PlanningNo}</td>
    //                <td>${row.MatrClass}</td>
    //                <td>${row.MatrCode}</td>
    //            </tr>
    //        `).join('')}
    //        </tbody>
    //    </table>
    //`;

    //        Swal.fire({
    //            icon: 'warning',
    //            title: 'Please specify Ratio Fabric',
    //            html: `
    //        The following items require a valid <strong>Ratio Fabric</strong>:<br><br>
    //        ${listText}
    //    `,
    //            width: '50%',
    //            confirmButtonText: 'OK'
    //        });

    //        return;
    //    }



        $scope.selectedMaterials = $scope.materials.filter(m => !m.PONo || m.PONo.trim() === "" &&
            m.PoQty > 0);

        $scope.selectedSuppliers = $scope.poTempList.filter(supp =>
            supp.Checked == 1 &&
            $scope.usedSuppliers.includes(supp.Supplier)
        );

        ////POQTY มากกว่า 0 และที่ยังไม่เปิด PO
        // Step 1: Filter วัสดุที่ยังไม่เปิด PO และ Supplier อยู่ใน selectedSuppliers
        $scope.selectedMaterialsPoQty = $scope.selectedMaterials.filter(m =>
            (!m.PONo || m.PONo.trim() === "") &&
            m.PoQty > 0 &&
            $scope.selectedSuppliers.some(supp => supp.Supplier === m.SupplierCode)
        );

        // Step 2: Group by SupplierCode
        const groupedBySupplier = {};
        $scope.selectedMaterialsPoQty.forEach(m => {
            if (!groupedBySupplier[m.SupplierCode]) {
                groupedBySupplier[m.SupplierCode] = [];
            }
            groupedBySupplier[m.SupplierCode].push(m);
        });


        //ListSupp
        $scope.selectedSuppliersList = $scope.poTempList.filter(supp =>
            groupedBySupplier.hasOwnProperty(supp.Supplier)
        );




        if ($scope.selectedSuppliersList.length === 0 || $scope.selectedMaterialsPoQty.length === 0) {
            Swal.fire({
                icon: 'warning',
                title: 'Warning',
                text: 'Please select Supplier and Material before generating PO.'
            });
            return;
        }


        // 1. ดึง EmpNo จาก URL และเซ็ตเป็น public ตัวแปร
        $scope.UserEmpNo = getQueryParam("EmpNo") || 'SYSTEM'; // กัน undefined

        console.log("✅ UserEmpNo:", $scope.UserEmpNo); // ตรวจสอบ

        console.log($scope.selectedSuppliersList);

        const requestType = $scope.selectedRequest.PlanningNo.startsWith("YM") ? "Memo" : "Order";

        $scope.saveList = $scope.selectedSuppliersList.map(supp => {
            const header = {
                PlanningNo: $scope.selectedRequest.PlanningNo,
                RequestType: requestType,
                PONo: '',
                PODate: new Date(),
                CompanyCode: 'YPT',
                CustCode: $scope.selectedRequest.Customer,
                SuppCode: supp.Supplier,
                SuppContact: supp.Contact,
                Season: supp.Season,
                PaymentTerm: supp.PaymentTerm,
                CreditDay: supp.CreditDay,
                PriceTerm: supp.PriceTerm,
                PaymentDetail: supp.PaymentDetail,
                Currency: supp.Currency === 'THB' ? 'BHT' : supp.Currency,
                WarehouseIN: supp.WarehouseIN,
                TypePO: supp.TypePO,
                TypeImport: supp.TypeImport,
                ShipBy: '',
                ETDDate: $scope.minCutDate, //supp.ETDDate วันตัด
                ETADate: supp.ETADate,
                FinalETADate: $scope.minSewDate, // supp.FinalETADate วันเย็บ
                ExFacDate: supp.ExFacDate,
                ETAYptDate: supp.ETAYptDate,
                Amount: 0,
                CreateBy: $scope.UserEmpNo,
                /* GennCreateDate: new Date(),*/
                EditBy: $scope.UserEmpNo,
                EditDate: null,
                ShippingForm: '',
                ShipTo: supp.WarehouseIN,
                PurchaseType: '',
                StatusGenn: true,
                YPTStatus: true,
                YPTPODepartment: $scope.selectedRequest.YPTPODepartment
                /*  Cancel: 0*/
            };

            const materialsPerSupp = $scope.selectedMaterialsPoQty.filter(m => m.SupplierCode === supp.Supplier);


            return {
                header: header,
                details: materialsPerSupp
            };
        });




        //Swal.fire({
        //    title: 'Are you sure?',
        //    text: `You are about to generate ${$scope.saveList.length} PO(s).`,
        //    icon: 'warning',
        //    showCancelButton: true,
        //    confirmButtonText: '✅ Confirm Generate PO',
        //    cancelButtonText: '❌ Cancel',
        //    reverseButtons: true
        //}).then((result) => {
        //    if (result.isConfirmed) {
        //        Swal.fire({
        //            title: 'Generating PO...',
        //            text: '⏳ ระบบกำลัง Trigger...\nกรุณารอประมาณ 1 นาที',
        //            allowOutsideClick: false,
        //            didOpen: () => {
        //                Swal.showLoading();
        //            }
        //        });


        //        $scope.loading = true;

        //        let chunks = _.chunk($scope.saveList, 20);
        //        let completed = 0;
        //        let allGeneratedPOs = [];

        //        //Edit 19082025
        //        chunks.forEach((chunk, i) => {
        //            $http.post(window.baseUrl + 'Home/SavePOWithDetailsLog', chunk, {
        //                headers: { 'Content-Type': 'application/json' }
        //            }).then(function (res) {
        //                completed++;

        //                if (res.data.success && res.data.generatedPOs) {
        //                    allGeneratedPOs = allGeneratedPOs.concat(res.data.generatedPOs);
        //                }

        //                if (completed === chunks.length) {
        //                    Swal.close();

        //                    const planningNo = $scope.saveList[0].header.PlanningNo;

        //                    const suppCodes = $scope.saveList
        //                        .map(m => typeof m?.header?.SuppCode === 'string' ? m.header.SuppCode.trim() : null)
        //                        .filter(code => !!code);
        //                    const uniqueSuppCodes = [...new Set(suppCodes)];
        //                    const suppCodesStr = uniqueSuppCodes.join(',');

        //                    // ✅ ดึงไฟล์ Excel ผ่าน XMLHttpRequest เพื่อให้แน่ใจว่าโหลดเสร็จก่อน
        //                    const xhr = new XMLHttpRequest();
        //                    xhr.open('GET', `${window.baseUrl}Home/ExportPurchaseOrderExcel?planningNo=${planningNo}&suppCodes=${suppCodesStr}`, true);
        //                    xhr.responseType = 'blob';

        //                    xhr.onload = function () {
        //                        if (xhr.status === 200) {
        //                            const blob = new Blob([xhr.response], { type: 'application/vnd.ms-excel' });
        //                            const url = window.URL.createObjectURL(blob);

        //                            const a = document.createElement('a');
        //                            a.href = url;

        //                            const now = new Date();
        //                            const timestamp = now.toISOString().slice(0, 19).replace(/[-T:]/g, ''); // yyyyMMddHHmmss
        //                            a.download = `PO_${planningNo}_${timestamp}.xls`;

        //                            document.body.appendChild(a);
        //                            a.click();
        //                            document.body.removeChild(a);
        //                            window.URL.revokeObjectURL(url);

        //                            // ✅ แจ้งผลหลังโหลดไฟล์แล้ว
        //                            Swal.fire({
        //                                icon: 'success',
        //                                title: 'PO Generated Successfully',
        //                                html: `PO Numbers:<br><b>${allGeneratedPOs.join('<br>')}</b>`
        //                            }).then(() => window.location.reload());
        //                        } else {
        //                            Swal.fire({
        //                                icon: 'error',
        //                                title: 'Download Failed',
        //                                text: 'Export ไม่สำเร็จ กรุณาติดต่อ IT'
        //                            });
        //                        }
        //                    };

        //                    xhr.onerror = function () {
        //                        Swal.fire({
        //                            icon: 'error',
        //                            title: 'Download Error',
        //                            text: 'เกิดข้อผิดพลาดขณะดาวน์โหลดไฟล์'
        //                        });
        //                    };

        //                    xhr.send();
        //                }
        //            });
        //        });
        //    } else if (result.dismiss === Swal.DismissReason.cancel) {
        //        Swal.fire({
        //            icon: 'info',
        //            title: 'Cancelled',
        //            text: 'No action was taken.'
        //        });
        //    }
        //});


        Swal.fire({

            title: 'Are you sure?',
            text: `You are about to generate ${$scope.saveList.length} PO(s).`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: '✅ Confirm Generate PO',
            cancelButtonText: '❌ Cancel',
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {

                // ✅ แสดงตลอดจนกว่าจะโหลดไฟล์เสร็จ
                Swal.fire({
                    title: 'Generating PO...',
                    html: '⏳ ระบบกำลังสร้างไฟล์เพื่อ Import...<br>กรุณารอสักครู่',
                    allowOutsideClick: false,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });

                $scope.loading = true;

                console.log("✅ CreateBy = ", $scope.UserEmpNo);

                let chunks = _.chunk($scope.saveList, 20);
                let completed = 0;
                let allGeneratedPOs = [];

                chunks.forEach((chunk, i) => {
                    $http.post(window.baseUrl + 'Home/SavePOWithDetailsLog', chunk, {
                        headers: { 'Content-Type': 'application/json' }
                    }).then(function (res) {
                        completed++;

                        if (res.data.success && res.data.generatedPOs) {
                            allGeneratedPOs = allGeneratedPOs.concat(res.data.generatedPOs);
                        }

                        // ✅ เมื่อ save ครบทุก chunk แล้วค่อย export
                        if (completed === chunks.length) {
                            const planningNo = $scope.saveList[0].header.PlanningNo;
                            const suppCodes = $scope.saveList
                                .map(m => typeof m?.header?.SuppCode === 'string' ? m.header.SuppCode.trim() : null)
                                .filter(code => !!code);
                            const uniqueSuppCodes = [...new Set(suppCodes)];
                            const suppCodesStr = uniqueSuppCodes.join(',');

                            // ✅ ส่ง Request โหลด Excel
                            const xhr = new XMLHttpRequest();
                            xhr.open('GET', `${window.baseUrl}Home/ExportPurchaseOrderExcel?planningNo=${planningNo}&suppCodes=${suppCodesStr}`, true);
                            xhr.responseType = 'blob';

                            xhr.onload = function () {
                                Swal.close(); // ✅ ปิดหลังจากโหลดไฟล์เสร็จ

                                if (xhr.status === 200) {
                                    const blob = new Blob([xhr.response], { type: 'application/vnd.ms-excel' });
                                    const url = window.URL.createObjectURL(blob);

                                    const a = document.createElement('a');
                                    a.href = url;

                                    const now = new Date();

                                    const datePart = now.toISOString().slice(0, 10).replace(/-/g, '');      // yyyyMMdd
                                    const timePart = now.toTimeString().slice(0, 8).replace(/:/g, '');      // HHmmss

                                    const timestamp = `${datePart}_${timePart}`; // → 20250819_143522

                                    a.download = `PO_${planningNo}_${timestamp}.xls`;


                                    document.body.appendChild(a);
                                    a.click();
                                    document.body.removeChild(a);
                                    window.URL.revokeObjectURL(url);

                                    // ✅ แสดงผลสำเร็จหลังดาวน์โหลด
                                    Swal.fire({
                                        icon: 'success',
                                        title: 'PO Generated Successfully',
                                        html: `PO Numbers:<br><b>${allGeneratedPOs.join('<br>')}</b>`
                                    }).then(() => window.location.reload());

                                } else {
                                    Swal.fire({
                                        icon: 'error',
                                        title: 'Download Failed',
                                        text: 'Export ไม่สำเร็จ'
                                    });
                                }
                            };

                            xhr.onerror = function () {
                                Swal.close();
                                Swal.fire({
                                    icon: 'error',
                                    title: 'Download Error',
                                    text: 'เกิดข้อผิดพลาดขณะดาวน์โหลดไฟล์'
                                });
                            };

                            xhr.send();
                        }
                    });
                });
            } else if (result.dismiss === Swal.DismissReason.cancel) {
                Swal.fire({
                    icon: 'info',
                    title: 'Cancelled',
                    text: 'No action was taken.'
                });
            }
        });






    };


    $scope.LoadPOLogs = function () {
        $http.get(window.baseUrl + 'Home/GetPOLogList')
            .then(function (res) {
                $scope.poLogs = res.data;
                $timeout(function () {
                    const tableId = '#logTable';
                    if ($.fn.DataTable.isDataTable(tableId)) {
                        $(tableId).DataTable().destroy();
                    }

                    $(tableId).DataTable({
                        pageLength: 10,
                        ordering: true,
                        responsive: true,
                        autoWidth: false,
                        language: {
                            search: '🔍 Search:',
                            emptyTable: 'No PO Logs found.',
                            paginate: {
                                previous: 'Previous',
                                next: 'Next'
                            }
                        }
                    });
                }, 0);
            });
    };


    // 13072025
    var logTab = document.getElementById("log-tab");
    if (logTab) {
        logTab.addEventListener('click', function () {
            $scope.LoadPOLogs();
        });
    }




    $scope.showMissingSupplierDetail = function (planningNo) {
        if (!planningNo) return;

        $http.post(window.baseUrl + 'Home/GetMissingSupplierByPlanningNo', {
            planningNo: planningNo
        }).then(function (response) {
            $scope.missingSupplierList = response.data;

            // แสดง Modal
            $('#missingSupplierModal').modal('show');
        }, function (error) {
            console.error("❌ ไม่สามารถโหลดข้อมูลที่ไม่มี Supplier ได้", error);
        });
    };


    $scope.showOrderMaterialDetail = function (orderNo, planningNo) {
        if (!orderNo || !planningNo) return;

        $scope.selectedOrderNo = orderNo;


        $http.post(window.baseUrl + 'Home/GetMatrByOrder', {
            orderNo: orderNo,
            planningNo: planningNo
        }).then(function (response) {
            $scope.materialList = response.data || [];
            $('#matrDetailModal').modal('show');
        }, function (error) {
            console.error("❌ Error loading material list", error);
        });
    };

    $scope.isConfirmed = function (val) {

        return parseInt(val) === 1;
    };


    $scope.setSelectedRow = function (row) {
        $scope.selectedRow = row;
    };


    $scope.CheckRatio = function (EmpNo) {

        $http.post(window.baseUrl + 'Home/GetDataRatio').then(function (response) {
            $scope.listdataRatio = response.data;
            $timeout(function () {
                const table = $('#RatioTable');

                if ($.fn.DataTable.isDataTable(table)) {
                    table.DataTable().destroy();
                }

                table.DataTable({
                    data: $scope.listdataRatio,
                    columns: [
                        {
                            data: null,
                            title: '#',
                            render: function (data, type, row, meta) {
                                return meta.row + 1;
                            },
                            className: 'text-left'
                        },
                        { data: 'PlanningNo', title: 'PlanningNo' },
                        { data: 'OrderNo', title: 'OrderNo' },
                        { data: 'MatrClass', title: 'MatrClass' },
                        { data: 'MatrCode', title: 'MatrCode' },
                        { data: 'Color', title: 'Color' },
                        //{ data: 'Size', title: 'Size' },
                        { data: 'Unit', title: 'Unit' },

                        {
                            data: 'ReqQty',
                            render: $.fn.dataTable.render.number(',', '.', 4),
                            className: 'text-end'
                        },
                        {
                            data: 'RatioQty',
                            title: 'RatioQty',
                            render: function (data, type, row, meta) {
                                return '<input type="number" class="form-control form-control-sm text-end ratio-input" ' +
                                    'value="' + (data ?? '') + '" data-index="' + meta.row + '" ' +
                                    'style="background-color: #fff3cd;" />';
                            }
                        }
                    ],
                    pageLength: 25,
                    lengthMenu: [10, 25, 50, 100],
                    language: {
                        search: '🔍 Search:',
                        dom: 'rtip',    // ❌ ตัด 'l' ออก → ไม่แสดง Show X entries
                        emptyTable: 'ไม่พบข้อมูล Order ใน Planning นี้'
                    }
                });



                // ✅ on edit input
                table.on('change', '.ratio-input', function () {
                    const index = $(this).data('index');
                    const value = parseFloat($(this).val()) || 0;
                    $scope.listdataRatio[index].RatioQty = value;
                    editedRows[index] = true;
                    $scope.$apply();
                });






                table.find('tbody').off('click', 'tr').on('click', 'tr', function () {
                    // ลบคลาสที่แถวอื่น
                    table.find('tr').removeClass('table-active');

                    // ใส่คลาสให้แถวที่คลิก
                    $(this).addClass('table-active');



                });

            }, 300);
        });

    };


    $scope.material = {}; // เก็บข้อมูลจาก form
    let editedRows = {};

    $scope.saveMaterial = function () {
        if (!$scope.materialForm.$valid) {
            alert("กรุณากรอกข้อมูลให้ครบถ้วน");
            return;
        }


        $http.post(window.baseUrl + 'Home/InsertMaterial', $scope.material).then(function (res) {
            //alert('✅ บันทึกเรียบร้อยแล้ว');



            Swal.fire({
                icon: 'success',
                title: '✅ บันทึกเรียบร้อยแล้ว',
                /*  html: `PO Numbers:<br><b>${res.data.generatedPOs.join('<br>')}</b>` */
            }).then(() => {
                $scope.loadRatioData();
            });

            $('#RatioModal').modal('hide');

        }, function (err) {
            console.error(err);

            Swal.fire({
                icon: 'error',
                title: 'Server Error',
                text: '❌ เกิดข้อผิดพลาด'
            });
        });
    };

    $scope.loadRatioData = function () {
        $http.post(window.baseUrl + 'Home/GetDataRatio').then(function (response) {
            $scope.listdataRatio = response.data;

            const table = $('#RatioTable');

            if ($.fn.DataTable.isDataTable(table)) {
                table.DataTable().clear().destroy();
            }

            table.DataTable({
                data: $scope.listdataRatio,
                destroy: true,
                deferRender: true,
                autoWidth: false,
                scrollX: true, // ✅ เปิด scroll แนวนอน
                columns: [
                    {
                        data: null,
                        title: '#',
                        render: function (data, type, row, meta) {
                            return meta.row + 1;
                        },
                        className: 'text-left'
                    },
                    { data: 'PlanningNo', title: 'PlanningNo' },
                    { data: 'OrderNo', title: 'OrderNo' },
                    {
                        data: 'MatrClass',
                        title: 'MatrClass',
                        /*                        width: '300px' // ✅ กำหนดความกว้าง*/
                    },
                    { data: 'MatrCode', title: 'MatrCode' },
                    { data: 'Color', title: 'Color' },
                    //{ data: 'Size', title: 'Size' },
                    { data: 'Unit', title: 'Unit' },
                    {
                        data: 'ReqQty',
                        render: $.fn.dataTable.render.number(',', '.', 4),
                        className: 'text-end'
                    },
                    {
                        data: 'RatioQty',
                        title: 'RatioQty',
                        render: function (data, type, row, meta) {
                            return '<input type="number" class="form-control form-control-sm text-end ratio-input" ' +
                                'value="' + (data ?? '') + '" data-index="' + meta.row + '" ' +
                                'style="background-color: #fff3cd;" />';
                        }
                    }
                ],
                pageLength: 25,
                lengthMenu: [10, 25, 50, 100],
                language: {
                    search: '🔍 Search:',
                    pageLength: 25, // ✅ กำหนดแสดง 25 แถวเสมอ
                    emptyTable: 'ไม่พบข้อมูล Order ใน Planning นี้'
                }
            });

            // ✅ input filter
            $('#searchPlanning').on('keyup', function () {
                dt.column(1).search(this.value).draw();
            });

            $('#searchOrder').on('keyup', function () {
                dt.column(2).search(this.value).draw();
            });

            // ✅ on edit input
            table.on('change', '.ratio-input', function () {
                const index = $(this).data('index');
                const value = parseFloat($(this).val()) || 0;
                $scope.listdataRatio[index].RatioQty = value;
                editedRows[index] = true;
                $scope.$apply();
            });


            // ✅ Adjust columns เมื่อ tab ถูกเปิด
            $('a[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {
                const target = $(e.target).attr('href');
                if (target === '#RatioPoTab') {
                    $('#RatioTable').DataTable().columns.adjust().draw();
                }
            });

            // ✅ หาก tab ถูกเปิดอยู่แล้วตอนโหลด
            if ($('#RatioPoTab').hasClass('active')) {
                $('#RatioTable').DataTable().columns.adjust().draw();
            }
        });
    };


    //10072025

    $scope.saveFilteredRatio = function () {
        const table = $('#RatioTable').DataTable();
        const filteredIndexes = table.rows({ filter: 'applied' }).indexes().toArray();

        const toSave = filteredIndexes
            .filter(idx => editedRows[idx]) // เฉพาะที่แก้ไข
            .map(idx => $scope.listdataRatio[idx]);

        if (toSave.length === 0) {
            Swal.fire("ไม่มีรายการที่แก้ไข");
            return;
        }

        let savePromises = toSave.map(item => {
            return $http.post(window.baseUrl + 'Home/InsertMaterial', item);
        });

        Promise.all(savePromises).then(function () {
            Swal.fire({
                icon: 'success',
                title: '✅ Save Complete',
                showConfirmButton: false,
                timer: 1200
            }).then(() => {
                // โหลดใหม่เฉพาะที่มีการแก้ไข
                toSave.forEach(updated => {
                    const index = $scope.listdataRatio.findIndex(x =>
                        x.PlanningNo === updated.PlanningNo &&
                        x.OrderNo === updated.OrderNo &&
                        x.MatrCode === updated.MatrCode &&
                        x.Color === updated.Color
                    );
                    if (index >= 0) {
                        $scope.listdataRatio[index].RatioQty = updated.RatioQty;
                    }
                });

                editedRows = {}; // reset
                $('#RatioTable').DataTable().clear().rows.add($scope.listdataRatio).draw();
            });
        }).catch(function (err) {
            console.error(err);
            Swal.fire('❌ เกิดข้อผิดพลาด');
        });
    };


    $scope.filterRatioData = function () {
        const planningVal = $('#searchPlanning').val().trim();
        const orderVal = $('#searchOrder').val().trim();

        const dt = $('#RatioTable').DataTable();
        dt.column(1).search(planningVal, true, false); // PlanningNo = column 1
        dt.column(2).search(orderVal, true, false);    // OrderNo = column 2
        dt.draw();
    };

    $scope.clearRatioFilter = function () {
        $('#searchPlanning').val('');
        $('#searchOrder').val('');

        // ✅ reload ข้อมูลใหม่ทั้งหมด
        $scope.loadRatioData();

        // ✅ แสดง swal แจ้งเตือน
        Swal.fire({
            icon: 'success',
            title: '✅ Refresh Complete',
            showConfirmButton: false,
            timer: 1200
        });
    };

    //13072025

    $scope.goToMasterLeadTime = function (EmpNo) {
        window.location.href = window.baseUrl + "Home/MasterLeadTime?EmpNo=" + EmpNo;
    };


    $scope.leadTime = {
        SupplierCode: '',
        SupplierName: '',
        CountryCode: '',
        MatrClass: '',
        MatrCode: '',
        Season: '',
        LT_FabricDays: 0,
        ClearanceDays: 4,
        RatioDays: 7,
        TransitDays: 0
    };



    $scope.openAddLeadTimeModal = function () {
        // 🧼 เคลียร์ค่าฟอร์มก่อนเปิด
        $scope.leadTime = {
            SupplierCode: '',
            SupplierName: '',
            CountryCode: '',
            MatrClass: '',
            MatrCode: '',
            Season: '',
            LT_FabricDays: 0,
            ClearanceDays: 4,
            RatioDays: 7,
            TransitDays: 0
        };


        /*  ✅ เปิด Modal ด้วย Bootstrap 5*/
        const modalEl = document.getElementById('modalAddLeadTime');
        if (modalEl) {
            const modal = new bootstrap.Modal(modalEl);
            modal.show();
        } else {
            console.warn("❌ modalAddLeadTime ยังไม่ถูกโหลด");
        }
    };

    $scope.LoadMasterLeadTimeCountry = function (EmpNo) {
        /* $scope.UserEmpNo = EmpNo;*/
        $http.get(window.baseUrl + 'Home/GetMasterLeadTimeCountry')
            .then(function (res) {
                $scope.masterCountryList = res.data;

                $timeout(function () {
                    const tableId = '#countryLeadTimeTable';
                    if ($.fn.DataTable.isDataTable(tableId)) {
                        $(tableId).DataTable().destroy();
                    }

                    $(tableId).DataTable({
                        pageLength: 10,
                        ordering: true,
                        responsive: true,
                        autoWidth: false,
                        language: {
                            search: '🔍 Search:',
                            emptyTable: 'No Country Lead Time found.',
                            paginate: {
                                previous: 'Previous',
                                next: 'Next'
                            }
                        }
                    });
                }, 0);
            });
    };

    $scope.masterCountryListCombo = [];
    $scope.supplierLeadTimeCombo = [];

    $scope.LoadMasterLeadTimeCountryCombo = function (EmpNo) {
        $scope.UserEmpNo = EmpNo;
        $http.get(window.baseUrl + 'Home/GetMasterLeadTimeCountry')
            .then(function (res) {
                $scope.masterCountryListCombo = res.data;
            });
    };
    $scope.editCountry = function (row) {
        console.log("Edit Country:", row);
        // ตัวอย่าง: เปิด modal
        $scope.leadTime = angular.copy(row);
        $('#modalAddLeadTime').modal('show');
    };

    $scope.deleteCountry = function (row) {
        Swal.fire({
            title: 'คุณแน่ใจหรือไม่?',
            text: `ต้องการลบ "${row.CountryName}" ใช่หรือไม่?`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'ใช่, ลบเลย',
            cancelButtonText: 'ยกเลิก'
        }).then((result) => {
            if (result.isConfirmed) {
                $http.post(window.baseUrl + 'Home/DeleteMasterLeadTimeCountry', row)
                    .then(res => {
                        Swal.fire('ลบแล้ว!', '', 'success');
                        $scope.LoadMasterLeadTimeCountry(); // โหลดใหม่
                    });
            }
        });
    };

    $scope.goBackToPOMain = function (EmpNo) {
        window.location.href = window.baseUrl + 'Home/POMain?EmpNo=' + EmpNo;
    };

    $scope.openCountryTableModal = function () {

        /*$scope.LoadMasterLeadTimeCountry();*/


        $('#modalCountryTable').modal('show');
    };


    $scope.updateTransitDays = function (row) {

        if (row.TransitDays === null || row.TransitDays === undefined) {
            row.TransitDays = 0;
        }
        //if (!row.TransitDays || isNaN(row.TransitDays)) {
        //    Swal.fire({
        //        icon: 'error',
        //        title: 'Invalid Input',
        //        text: '❌ Please enter a valid Transit Days.'
        //    });
        //    return;
        //}

        if (row.ETDDay === null || row.ETDDay === undefined) {
            row.ETDDay = '';
        }
      
        $http.post(window.baseUrl + 'Home/UpdateTransitDays', {
            CountryCode: row.CountryCode,
            TransitDays: row.TransitDays,
            ETDDay: row.ETDDay,
            UpdateBy: $scope.UserEmpNo,
            CompanyCode: row.CompanyCode
        }).then(function (response) {
            if (response.data.success) {
                Swal.fire({
                    icon: 'success',
                    title: '✅ Updated Successfully',
                    text: 'Transit Days updated for ' + row.CountryName,
                    confirmButtonText: 'OK'
                }).then(() => {
                    // ✅ อัปเดตวันที่ล่าสุดหลังจากกด OK
                    row.LastUpdate = new Date();
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: '❌ Update Failed',
                    text: response.data.message || 'Unexpected error occurred.'
                });
            }
        }).catch(function (error) {
            Swal.fire({
                icon: 'error',
                title: '❌ Error',
                text: error.statusText || 'An error occurred during update.'
            });
        });
    };


    $scope.LoadSupplierLeadTimeList = function (EmpNo) {
        $scope.UserEmpNo = EmpNo;

        $http.post(window.baseUrl + 'Home/GetSupplierLeadTimeList', {
            CompanyCode: 'YPT'
        }).then(function (res) {
            $scope.supplierLeadTimeLista = res.data;



            $timeout(function () {
                const tableId = '#supplierLeadTimeTable';
                if ($.fn.DataTable.isDataTable(tableId)) {
                    $(tableId).DataTable().destroy();
                }

                $(tableId).DataTable({
                    pageLength: 10,
                    ordering: true,
                    responsive: true,
                    autoWidth: false,
                    language: {
                        search: '🔍 Search:',
                        emptyTable: 'No PO Logs found.',
                        paginate: {
                            previous: 'Previous',
                            next: 'Next'
                        }
                    }
                });
            }, 0);

        });





        $scope.LoadMasterLeadTimeCountry()
        $scope.LoadMasterLeadTimeCountryCombo();
        $scope.LoadSupplierLeadTimeCombo();
    };



    $scope.onCountrySelected = function () {
        const selected = $scope.masterCountryListCombo.find(c => c.CountryName === $scope.leadTime.CountryName);

        if (selected) {
            $scope.leadTime.CountryCode = selected.CountryCode;
            $scope.leadTime.TransitDays = selected.TransitDays;

            if (selected.CountryName === 'Thailand') {
                $scope.leadTime.ClearanceDays = 0;
            }

        } else {
            $scope.leadTime.CountryCode = null;
            $scope.leadTime.TransitDays = 0;
        }
    };





    $scope.$watch('leadTime.CountryCode', function (newVal) {
        if (newVal) {
            const selected = $scope.masterCountryList.find(c => c.CountryCode === newVal);
            if (selected) {
                $scope.leadTime.TransitDays = selected.TransitDays;
            } else {
                $scope.leadTime.TransitDays = null;
            }
        } else {
            $scope.leadTime.TransitDays = null;
        }
    });

    /*    GetSupplierLeadTimeFillter  supplierLeadTimeCombo*/
    $scope.LoadSupplierLeadTimeCombo = function () {


        $http.post(window.baseUrl + 'Home/GetSupplierLeadTimeFillter', {
            CompanyCode: 'YPT'
        }).then(function (res) {
            $scope.supplierLeadTimeCombo = res.data;

            $scope.setDistinctSupplierCombo();
        });


    };



    $scope.onSupplierNameChange = function () {
        const found = $scope.supplierLeadTimeCombo.find(x =>
            x.SupplierName.trim().toLowerCase() === ($scope.leadTime.SupplierName || '').trim().toLowerCase()
        );
        if (found) {
            $scope.leadTime.SupplierCode = found.SupplierCode;
        } else {
            $scope.leadTime.SupplierCode = ''; // เคลียร์ถ้าไม่พบ
            $scope.leadTime.MatrCode = '';
        }
    };

    $scope.onSupplierCodeChange = function () {
        const found = $scope.supplierLeadTimeCombo.find(x =>
            x.SupplierCode.trim().toLowerCase() === ($scope.leadTime.SupplierCode || '').trim().toLowerCase()
        );
        if (found) {
            $scope.leadTime.SupplierName = found.SupplierName;
        } else {
            $scope.leadTime.SupplierName = ''; // เคลียร์ถ้าไม่พบ
            $scope.leadTime.MatrCode = '';
        }
    };


    $scope.setDistinctSupplierCombo = function () {
        $scope.uniqueSupplierNames = [];
        $scope.uniqueSupplierCodes = [];

        const nameSet = new Set();
        const codeSet = new Set();

        $scope.supplierLeadTimeCombo.forEach(item => {
            if (!nameSet.has(item.SupplierName)) {
                nameSet.add(item.SupplierName);
                $scope.uniqueSupplierNames.push(item);
            }

            if (!codeSet.has(item.SupplierCode)) {
                codeSet.add(item.SupplierCode);
                $scope.uniqueSupplierCodes.push(item);
            }
        });
    };

    $scope.filteredMatrCodes = function () {
        if (!$scope.leadTime.SupplierName || !$scope.leadTime.SupplierCode)
            return $scope.supplierLeadTimeCombo; // ✅ แสดงทั้งหมด;
        /*  [] ส่งค่าว่าง*/
        return $scope.supplierLeadTimeCombo.filter(x =>
            x.SupplierName === $scope.leadTime.SupplierName &&
            x.SupplierCode === $scope.leadTime.SupplierCode
        );
    };

    $scope.saveLeadTime = function (EmpNo) {
        const data = $scope.leadTime;



        // ✅ ตรวจสอบทุกฟิลด์หลักห้ามว่าง
        if (
            !data.SupplierCode || !data.SupplierName ||
            !data.CountryCode || !data.MatrClass ||
            !data.MatrCode || !data.Season ||
            data.LT_FabricDays === null || data.LT_FabricDays === undefined ||
            data.ClearanceDays === null || data.ClearanceDays === undefined ||
            data.RatioDays === null || data.RatioDays === undefined ||
            data.TransitDays === null || data.TransitDays === undefined
        ) {
            Swal.fire({
                icon: 'warning',
                title: '⚠️ กรุณากรอกข้อมูลให้ครบถ้วน',
                text: 'ทุกช่องข้อมูลจำเป็นต้องกรอกให้ครบถ้วนก่อนบันทึก',
            });
            return;
        }

        if (data.TransitDays === 0) {
            Swal.fire({
                icon: 'warning',
                title: '⚠️ กรุณาเพิ่มข้อมูล Master Lead time Country',
                text: 'กรุณาตรวจสอบ Master Lead time Country',
            });
            return;
        }

        // 🔄 ส่งข้อมูลไปที่ Controller
        $http.post(window.baseUrl + 'Home/SaveSupplierLeadTime', {
            model: data,
            user: EmpNo,
            company: "YPT"
        }).then(function (res) {
            if (res.data.success === true) {
                Swal.fire({
                    icon: 'success',
                    title: '✅ บันทึกสำเร็จ',
                    confirmButtonText: 'OK',
                }).then(() => {
                    // ✅ ปิด Modal
                    const modal = bootstrap.Modal.getInstance(document.getElementById('modalAddLeadTime'));
                    if (modal) modal.hide();

                    // 🔄 โหลดข้อมูลใหม่
                    $scope.LoadSupplierLeadTimeList();
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: '❌ บันทึกล้มเหลว',
                    text: res.data.message || 'ไม่สามารถบันทึกข้อมูลได้'
                });
            }



        }).catch(function (err) {
            Swal.fire({
                icon: 'error',
                title: '❌ เกิดข้อผิดพลาด',
                text: err.statusText || 'เกิดข้อผิดพลาดในการเชื่อมต่อเซิร์ฟเวอร์'
            });
        });
    };

    $scope.onMatrCodeChange = function () {
        const selected = $scope.supplierLeadTimeCombo.find(x => x.MatrCode === $scope.leadTime.MatrCode);

        if (selected) {
            // Set MatrClass
            $scope.leadTime.MatrClass = selected.MatrClass;


        } else {
            // ถ้าไม่เจอ ให้เคลียร์
            $scope.leadTime.MatrClass = '';
        }
    };

    $scope.openEditLeadTimeModal = function (row) {
        // 🔄 กำหนดค่าที่เลือกเข้า leadTime เพื่อแก้ไข
        $scope.leadTime = {
            SupplierCode: row.SupplierCode,
            SupplierName: row.SupplierName,
            CountryCode: row.CountryCode,
            CountryName: row.CountryName,
            MatrClass: row.MatrClass,
            MatrCode: row.MatrCode,
            Season: row.Season,
            LT_FabricDays: row.LT_FabricDays,
            ClearanceDays: row.ClearanceDays,
            RatioDays: row.RatioDays,
            TransitDays: row.TransitDays
        };

        // ✅ เปิด Modal แก้ไข
        const modalEl = document.getElementById('modalUpdateLeadTime');
        if (modalEl) {
            const modal = new bootstrap.Modal(modalEl);
            modal.show();
        } else {
            console.warn("❌ modalUpdateLeadTime ยังไม่ถูกโหลด");
        }
    };



    $scope.UpdateLeadTime = function (EmpNo) {
        const data = $scope.leadTime;
        console.log(data);
        if (!data || !data.LT_FabricDays) {
            Swal.fire({
                icon: 'warning',
                title: '⚠️ ไม่สามารถอัปเดต',
                text: 'ข้อมูลไม่ครบถ้วน'
            });
            return;
        }

        $http.post(window.baseUrl + 'Home/UpdateSupplierLeadTime', {
            model: data,
            user: EmpNo,
            company: "YPT"
        }).then(function (res) {
            if (res.data.success === true) {
                Swal.fire({
                    icon: 'success',
                    title: '✅ Update Successful',
                    text: 'Lead time data has been updated.',
                    confirmButtonText: 'OK'
                }).then(() => {
                    const modal = bootstrap.Modal.getInstance(document.getElementById('modalUpdateLeadTime'));
                    if (modal) modal.hide();

                    /*  $scope.LoadSupplierLeadTimeList(EmpNo);*/ // โหลดใหม่

                    //$scope.goToMasterLeadTime(EmpNo);
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: '❌ อัปเดตล้มเหลว',
                    text: res.data.message || 'เกิดข้อผิดพลาด'
                });
            }
        }).catch(function (err) {
            Swal.fire({
                icon: 'error',
                title: '❌ เกิดข้อผิดพลาด',
                text: err.statusText || 'เชื่อมต่อเซิร์ฟเวอร์ไม่ได้'
            });
        });
    };

    //20072025

    $scope.showDetailsForRow = function (row) {
        if (!row || row.FreeQty === 0) return;

        const params = {
            planningNo: row.PlanningNo,
            orderNo: row.OrderNo,
            supplierCode: row.SupplierCode,
            matrClass: row.MatrClass,
            matrCode: row.MatrCode,
            color: row.Color,
            size: row.Size
        };

        // 🔄 ดึงข้อมูล Order Allocation
        $http.post(window.baseUrl + 'Home/GetShowPur', params).then(function (response) {
            $scope.showOrderPur = response.data || [];
        });

        // 🔄 ดึงข้อมูล Lot
        $http.post(window.baseUrl + 'Home/GetShowLot', {
            matrClass: row.MatrClass,
            matrCode: row.MatrCode,
            color: row.Color,
            sizx: row.Size
        }).then(function (response) {
            $scope.showLot = response.data || [];
        });

        // ✅ เปิด Modal
        $('#modalShowDetails').modal('show');
    };

    $scope.getTotalReqQty = function () {
        if (!$scope.showOrderPur) return 0;
        return $scope.showOrderPur.reduce(function (sum, item) {
            return sum + (parseFloat(item.ReqQty) || 0);
        }, 0);
    };

    $scope.getTotalStkFreeQty = function () {
        if (!$scope.showLot) return 0;
        return $scope.showLot.reduce(function (sum, lot) {
            return sum + (parseFloat(lot.StkFreeQty) || 0);
        }, 0);
    };


    $scope.selectOrderRow = function (row) {
        $scope.selectedOrderReqRow = row;
    };

    $scope.selectLotRow = function (lot) {
        $scope.selectedLotRow = lot;
    };


    // 29072025
    $scope.checkAndOpenLeadTimeModal = function (rowIndex) {
        const row = $scope.materials[rowIndex];
        if (!row) return;

        const requestData = {
            CompanyCode: 'YPT', // ✅ ปรับตามระบบคุณ
            SupplierCode: row.SupplierCode,
            MatrClass: row.MatrClass,
            MatrCode: row.MatrCode
        };

        $http.post(window.baseUrl + 'Home/GetSupplierLeadTimeList', requestData)
            .then(function (res) {
                const result = res.data || [];

                const found = result.find(item =>
                    item.SupplierCode === row.SupplierCode &&
                    item.MatrClass === row.MatrClass &&
                    item.MatrCode === row.MatrCode
                );

                if (found) {
                    // ✏️ มี LeadTime → เปิด modal แก้ไข
                    $scope.openEditLeadTimeModal(found);
                } else {
                    // ➕ ยังไม่มี → เปิด modal เพิ่มใหม่
                    $scope.leadTime = {
                        SupplierCode: row.SupplierCode,
                        SupplierName: row.SupplierName || '',
                        CountryCode: row.CountryCode || '',
                        MatrClass: row.MatrClass,
                        MatrCode: row.MatrCode,
                        Season: row.Season || '',
                        LT_FabricDays: 0,
                        ClearanceDays: 4,
                        RatioDays: 7,
                        TransitDays: 0
                    };
                    $scope.openAddLeadTimeModal();
                }
            })
            .catch(function (err) {
                console.error("❌ ไม่สามารถตรวจสอบ LeadTime ได้:", err);
            });
    };


    $scope.clickFreeQty = function (rowIndex) {
        const row = $scope.materials[rowIndex];
        if (!row) return;

        // ✅ ลบ focus เดิม
        $('#materialTable tbody tr').removeClass('table-active');

        // ✅ เพิ่ม focus ปัจจุบัน
        const tableRow = $('#materialTable').DataTable().row(rowIndex).node();
        if (tableRow) $(tableRow).addClass('table-active');

        $scope.showDetailsForRow(row);
        //$scope.$apply();
    };



    // ====== State ======
    $scope.headerAll = [];   // ข้อมูลทั้งหมดจาก server
    $scope.filtered = [];   // ข้อมูลหลังกรอง (ใช้กับตาราง)
    $scope.filters = {       // ค่าที่ผู้ใช้กรอกในช่อง datalist
        PlanningNo: '',
        OrderNo: '',
        sOrderSeason: '',
        Style: '',
        Division: '',
        sCustomer: '',
        OrderQty: ''
    };

    // datalist options (distinct)
    $scope.planningNoList = [];
    $scope.orderNoList = [];
    $scope.sOrderSeasonList = [];
    $scope.styleList = [];
    $scope.divisionList = [];
    $scope.customerList = [];
    $scope.orderQtyList = [];

    // ====== Helpers ======
    function distinct(arr, key) {
        var seen = Object.create(null), out = [];
        for (var i = 0; i < arr.length; i++) {
            var v = arr[i][key];
            if (v === null || v === undefined || v === '') continue;
            if (!seen[v]) { seen[v] = true; out.push(v); }
        }
        return out;
    }

    function rebuildDatalists(base) {
        // PlanningNoให้เลือกจากทั้งหมด (ขยายฐานได้ทุกเมื่อ)
        $scope.planningNoList = distinct($scope.headerAll, 'PlanningNo');

        // ที่เหลือขึ้นกับฐานที่ถูกกรองแล้ว
        $scope.orderNoList = distinct(base, 'OrderNo');
        $scope.sOrderSeasonList = distinct(base, 'sOrderSeason');
        $scope.styleList = distinct(base, 'Style');
        $scope.divisionList = distinct(base, 'Division');
        $scope.customerList = distinct(base, 'sCustomer');
        $scope.orderQtyList = distinct(base, 'OrderQty');
    }

    function initOrRefreshDataTable() {
        $timeout(function () {
            var $tbl = $('#ratioTable');
            if ($.fn.DataTable.isDataTable($tbl)) {
                $tbl.DataTable().destroy();
            }
            $tbl.DataTable({
                paging: true,
                searching: true,
                info: true,
                lengthChange: true,
                pageLength: 5,
                language: {
                    lengthMenu: "Show _MENU_ entries",
                    search: "Search:",
                    paginate: { previous: "Previous", next: "Next" },
                    info: "Showing _START_ to _END_ of _TOTAL_ entries"
                }
            });
        }, 0);
    }


    // master + view
    $scope.headerAll = [];
    $scope.filtered = [];

    // filters/bindings
    $scope.filters = {
        PlanningNo: '',
        OrderNo: '',
        sOrderSeason: '',
        Style: '',
        Division: '',
        sCustomer: '',
        OrderQty: ''
    };

    // lists
    $scope.planningNoList = [];
    $scope.orderNoList = [];

    // utils
    function distinct(arr, key) {
        var seen = Object.create(null), out = [];
        for (var i = 0; i < arr.length; i++) {
            var v = arr[i][key];
            if (v === null || v === undefined || v === '') continue;
            if (!seen[v]) { seen[v] = true; out.push(v); }
        }
        return out;
    }
    function clearDetailFields() {
        $scope.filters.sOrderSeason = '';
        $scope.filters.Style = '';
        $scope.filters.Division = '';
        $scope.filters.sCustomer = '';
        $scope.filters.OrderQty = '';
    }
    function fillDetailsFromOrders(list) { // ใช้ค่า unique ของแต่ละฟิลด์ ถ้าไม่ unique ให้เว้นว่าง
        function uniqVal(key) {
            var set = distinct(list, key);
            return set.length === 1 ? set[0] : '';
        }
        $scope.filters.sOrderSeason = uniqVal('sOrderSeason');
        $scope.filters.Style = uniqVal('Style');
        $scope.filters.Division = uniqVal('Division');
        $scope.filters.sCustomer = uniqVal('sCustomer');
        $scope.filters.OrderQty = uniqVal('OrderQty');
    }

   
    $scope.GetLoadPage = function () {
        $http.post(window.baseUrl + 'Home/GetHeaderInfo', {})
            .then(function (res) {
                $scope.headerAll = res.data || [];
                $scope.filtered = angular.copy($scope.headerAll);
                // datalist เริ่มต้น
                $scope.planningNoList = distinct($scope.headerAll, 'PlanningNo');
                $scope.orderNoList = distinct($scope.headerAll, 'OrderNo');
            }, function (err) {
                console.error('GetHeaderInfo error', err);
            });
    };

    // เมื่อเลือก PlanningNo -> กรองเฉพาะ OrderNo + ล้างรายละเอียด
    $scope.onPlanningChange = function () {
        var base = $scope.headerAll;
        clearDetailFields();
        $scope.filters.OrderNo = ''; // ล้าง OrderNo ที่เลือกไว้

        if ($scope.filters.PlanningNo) {
            base = base.filter(function (x) { return x.PlanningNo === $scope.filters.PlanningNo; });
            $scope.orderNoList = distinct(base, 'OrderNo'); // กรองเฉพาะ OrderNo
            $scope.filtered = base;                      // แสดงเฉพาะรายการของ Planning นี้
        } else {
            // ไม่เลือก Planning -> reset order list + table
            $scope.orderNoList = distinct($scope.headerAll, 'OrderNo');
            $scope.filtered = angular.copy($scope.headerAll);
        }
    };

   
    $scope.onOrderChange = function () {
        clearDetailFields();

        var base = $scope.headerAll;

        if ($scope.filters.PlanningNo) {
            base = base.filter(function (x) { return x.PlanningNo === $scope.filters.PlanningNo; });
        }
        if ($scope.filters.OrderNo) {
            base = base.filter(function (x) { return x.OrderNo === $scope.filters.OrderNo; });

            fillDetailsFromOrders(base); //input
    
            $scope.filtered = base; 
        } else {
           
            $scope.filtered = base;
        }
    };

    // ปุ่มเคลียร์ทั้งหมด
    $scope.clearFilters = function () {
        $scope.filters = { PlanningNo: '', OrderNo: '', sOrderSeason: '', Style: '', Division: '', sCustomer: '', OrderQty: '' };
        $scope.planningNoList = distinct($scope.headerAll, 'PlanningNo');
        $scope.orderNoList = distinct($scope.headerAll, 'OrderNo');
        $scope.filtered = angular.copy($scope.headerAll);
    };

    // start
    /*$scope.GetLoadPage();*/



    //GetRatioFabricData
    $scope.GetRatioListByOrder = function (EmpNo, orderNo) {
        $http.post(window.baseUrl + 'Home/GetRatioFabricPlan', { orderNo: orderNo })
            .then(function (res) {

         
                $scope.ratioColorDetail = res.data;

                console.log($scope.ratioColorDetail);
                // กำหนด default ให้ทุก input
                $scope.ratioColorDetail.forEach(c => {

                    c.FBWidth = c.FBWidth || "";

                    c.Plan.forEach(row => {
                        row.Usage1 = row.Usage1 || "";
                        row.Usage2 = row.Usage2 || "";
                        row.LengthYD = row.LengthYD || "";
                        row.LengthINCH = row.LengthINCH || "";
                        row.LengthMark = row.LengthMark || "";
                        row.UsedActual = row.UsedActual || "";
                        row.MrpWithBuffer = row.MrpWithBuffer || (row.Total * 1.02);
                        row.Leftover = row.Leftover || "";
                        row.ApprovedBy = row.ApprovedBy || "";
                    });
                });


                //รวม Qty ทุก Card
                $scope.grandTotalQty = $scope.ratioColorDetail
                    .map(c => c.TotalQty)
                    .reduce((a, b) => a + b, 0);


            }, function (err) {
                console.error("Error: ", err);
            });
    };


   
    // ✅ Mockup Data
    $scope.ratioList = [
        {
            DocNo: "RATIO-25-0001",
            PlanningNo: "0125090017",
            OrderNo: "YPSO-25-1157",
            Style: "FAN EDITION - HOME",
            Season: "SS25",
            CreateDate: new Date(2025, 8, 20), // 20 Sep 2025
            Status: ""
        },
        {
            DocNo: "RATIO-25-0002",
            PlanningNo: "0125090021",
            OrderNo: "YPSO-25-0393",
            Style: "52ME10000",
            Season: "SS25",
            CreateDate: new Date(2025, 8, 22), // 22 Sep 2025
            Status: ""
        },
        {
            DocNo: "RATIO-25-0003",
            PlanningNo: "0125090035",
            OrderNo: "YPSO-25-0356",
            Style: "12JABC11",
            Season: "FW25",
            CreateDate: new Date(2025, 8, 25), // 25 Sep 2025
            Status: ""
        }
    ];
    // ✅ Mockup Action
    $scope.editDoc = function (docNo) {
        alert("Edit clicked for " + docNo);
    };

    $scope.printDoc = function (docNo) {
        alert("Print clicked for " + docNo);
    };

    $scope.EmpNo =
        (window.AppContext && window.AppContext.EmpNo) ||
        (document.getElementById('hdEmpNo')?.value) || '';

    $scope.newDoc = function () {
        /* alert("Create new Ratio Document");*/
        var empNo = ($scope.EmpNo || '').trim(); // ✅ อย่าใช้ EmpNo ตรงๆ

        if (!empNo) {
            alert('ไม่พบ EmpNo กรุณาเข้าสู่ระบบใหม่ หรือกำหนด EmpNo ให้เรียบร้อย');
            return;
        }

        var url = (window.baseUrl || '/') + 'Home/RatioMain?EmpNo=' + encodeURIComponent(empNo);
        $window.location.href = url;
    };

    $scope.searchDoc = function () {
        alert("Search clicked! (filter logic will go here)");
    };

    // ✅ Init DataTable หลัง render เสร็จ
    $timeout(function () {
        if ($.fn.DataTable.isDataTable('#ratioTable')) {
            $('#ratioTable').DataTable().destroy();
        }

        $('#ratioTable').DataTable({
            paging: true,
            searching: true,
            info: true,
            lengthChange: true,
            pageLength: 5,
            language: {
                lengthMenu: "Show _MENU_ entries",
                search: "Search:",
                paginate: {
                    previous: "Previous",
                    next: "Next"
                },
                info: "Showing _START_ to _END_ of _TOTAL_ entries"
            }
        });
    }, 0);



    //$scope.goToMasterLeadTime = function (EmpNo) {
    //    window.location.href = window.baseUrl + "Home/MasterLeadTime?EmpNo=" + EmpNo;
    //};

  /*  RatioMain*/

});

