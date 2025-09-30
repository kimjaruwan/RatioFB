var app = angular.module('myApp', ['ui.grid']);
app.controller('MainPO', function ($scope) {

    console.log(5555);


  
});

//angular.module('myApp', ['ui.select',
//    'ngSanitize',
//    'ui.sortable',
//    'ui.grid',
//    'ui.grid.filtering',
//    'ui.grid.selection'
//])
//    .controller('MainPO', [
//        '$scope',
//        '$http',
//        '$timeout',
//        '$window',
//        'uiGridConstants', function ($scope, $http, $timeout, $window, uiGridConstants) {

//        $scope.selectedRowIndex = null;
//        $scope.setSelectedRow = function (index) {
//            $scope.selectedRowIndex = index;
//        };
//        $scope.ClearData = function () { location.reload(); };


//        $scope.data = [];
//        $scope.columns = [];
//        $scope.columnFilters = {};
//        $scope.currentPage = 1;
//        $scope.itemsPerPage = 100;
//        $scope.sortColumn = null;
//        $scope.sortReverse = false;
//        $scope.activeDropdown = null;
//        const changes = [];
//        $scope.columnOptionsCache = {}; 
//        $scope.columns = [
//            { FieldName: "Line", ColumnsName: "Line", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "OrderNo", ColumnsName: "OrderNo", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "PlanningNo", ColumnsName: "PlanNo", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "Customer", ColumnsName: "Cust", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "ProgramCode", ColumnsName: "Code", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "TypeName", ColumnsName: "Type", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "Color", ColumnsName: "Color", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "FabricReady", ColumnsName: "Fabric", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "UpReady", ColumnsName: "AccUp", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "DownReady", ColumnsName: "AccDown", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "PrintReady", ColumnsName: "PrintReady", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "PackReady", ColumnsName: "AccPack", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "Decoration", ColumnsName: "Dec.", ColumnsVisible: true, DataType: "text" },

//            { FieldName: "ShipDest", ColumnsName: "ShipDest", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "ManPower", ColumnsName: "Manpower", ColumnsVisible: false, DataType: "number" },
//            { FieldName: "SAM", ColumnsName: "SAM", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "SewStart", ColumnsName: "เริ่มเย็บ", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "SewAssembly", ColumnsName: "ประกอบตัว", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "SewFinish", ColumnsName: "เย็บจบ", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "ShipDate", ColumnsName: "ShipDate", ColumnsVisible: false, DataType: "date" },

//            { FieldName: "PSRDate", ColumnsName: "PSRDate", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "SewDays", ColumnsName: "SewDays", ColumnsVisible: true, DataType: "number" },

//            { FieldName: "Qty", ColumnsName: "Qty", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Cut", ColumnsName: "Cut", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Emboss", ColumnsName: "Emboss", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "EMB", ColumnsName: "EMB", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "QPrint", ColumnsName: "Print", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Heat", ColumnsName: "Heat", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "PRPad", ColumnsName: "PRPad", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Fusing", ColumnsName: "Fusing", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Bonding", ColumnsName: "Bonding", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "LaserCut", ColumnsName: "LaserCut", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Match", ColumnsName: "Match", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Out", ColumnsName: "Output", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Sew", ColumnsName: "Sewing", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "Qc", ColumnsName: "Qc", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLQty", ColumnsName: "BLQty", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLCut", ColumnsName: "BLCut", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLEmboss", ColumnsName: "BLEmboss", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLEMB", ColumnsName: "BLEMB", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLPrint", ColumnsName: "BLPrint", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLHeat", ColumnsName: "BLHeat", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLPRPad", ColumnsName: "BLPRPad", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLFusing", ColumnsName: "BLFusing", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLBonding", ColumnsName: "BLBonding", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLLaserCut", ColumnsName: "BLLaserCut", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLMatch", ColumnsName: "BLMatch", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLOut", ColumnsName: "BLOut", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLSew", ColumnsName: "BLSew", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "BLQc", ColumnsName: "BLQc", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "FabricClone", ColumnsName: "FabricClone", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "UpClone", ColumnsName: "UpClone", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "DownClone", ColumnsName: "DownClone", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "PrintClone", ColumnsName: "PrintClone", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "PackClone", ColumnsName: "PackClone", ColumnsVisible: false, DataType: "text" },
//            { FieldName: "Season", ColumnsName: "Season", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "Remark", ColumnsName: "Remark", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "DueDateRemark", ColumnsName: "DueRemark", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "LateDays", ColumnsName: "LateDays", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "PSRLates", ColumnsName: "PSRLates", ColumnsVisible: true, DataType: "number" },
//            { FieldName: "ProdCfm", ColumnsName: "ProConfirm", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "PurchaseStatus", ColumnsName: "PurchaseStatus", ColumnsVisible: true, DataType: "text" },
//            { FieldName: "CutDate", ColumnsName: "CutDate", ColumnsVisible: true, DataType: "date" },
//            { FieldName: "SewDate", ColumnsName: "SewDate", ColumnsVisible: true, DataType: "date" }
//        ];


//        $scope.columns.forEach(col => {
//            $scope.columnFilters[col.FieldName] = {
//                searchText: '',
//                selected: {},
//                selectAll: true,
//                startDate: null,
//                endDate: null,
//                minValue: null,
//                maxValue: null,
//                equalValue: null
//            };
//        });
//        $scope.isOpens = function (Id) {
//            $scope.isOpen = Id;
//        };
//        $scope.toggleColumn = function (column) {
//            $scope.isOpen = 1;
//        };
//        // Load data from backend SewingClone
//        $http.post(window.baseUrl + 'Home/QueSewingDataCloneNew').then(function (response) {
//            $scope.data = response.data;
//            $scope.updatePagination();
//            $timeout($scope.calculateStickyLeftPositions, 200);
//        });
//        // Sorting
//        $scope.sortBy = function (column) {
//            $scope.sortReverse = ($scope.sortColumn === column) ? !$scope.sortReverse : false;
//            $scope.sortColumn = column;
//        };
//        // Filter and Pagination
//        $scope.customColumnFilter = function (row) {
//            return $scope.columns.every(col => {
//                const fieldName = col.FieldName;
//                const filter = $scope.columnFilters[fieldName];
//                const value = row[fieldName];

//                if (col.DataType === 'date' && filter.startDate && filter.endDate && value) {
//                    const dateValue = new Date(value);
//                    if (dateValue < new Date(filter.startDate) || dateValue > new Date(filter.endDate)) return false;
//                }
//                if (col.DataType === 'number') {
//                    if (filter.minValue != null && value < filter.minValue) return false;
//                    if (filter.maxValue != null && value > filter.maxValue) return false;
//                }
//                if (filter.equalValue != null && value !== filter.equalValue) return false;
//                if (Object.keys(filter.selected).length > 0 && !filter.selected[value]) return false;
//                if (filter.searchText && (!value || value.toString().toLowerCase().indexOf(filter.searchText.toLowerCase()) === -1)) return false;

//                return true;
//            });
//        };



//        $scope.toggleSelectAll = function (fieldName) {
//            const options = $scope.getColumnOptions(fieldName);
//            const selectAll = $scope.columnFilters[fieldName].selectAll;
//            $scope.columnFilters[fieldName].selected = {};
//            if (selectAll) {
//                options.forEach(opt => $scope.columnFilters[fieldName].selected[opt] = true);
//            }
//        };

//        $scope.getColumnOptions = function (fieldName) {
//            return $scope.columnOptionsCache[fieldName] || [];
//        };


//        $scope.getVisibleColumnCount = function () {
//            return $scope.columns.filter(col => col.ColumnsVisible).length;
//        };

//        $scope.getStickyStyle = function (index) {
//            const styles = {};
//            if (index < 3) {
//                styles['sticky-col'] = true;
//                styles['sticky-col-' + index] = true;
//            } else if (index === $scope.getVisibleColumnCount()) {
//                styles['sticky-col'] = true;
//                styles['sticky-col-last'] = true;
//            }
//            return styles;
//        };


//        $scope.toggleDropdown = function (event, fieldName) {
//            event.stopPropagation();

//            var dropdownMenu = event.currentTarget.nextElementSibling;

//            if ($scope.activeDropdown && $scope.activeDropdown !== dropdownMenu) {
//                $scope.activeDropdown.classList.remove('show');
//            }

//            dropdownMenu.classList.toggle('show');
//            $scope.activeDropdown = dropdownMenu;

//            // อัปเดต options เฉพาะตอนเปิด
//            if (dropdownMenu.classList.contains('show')) {
//                $scope.updateColumnOptions(fieldName);
//            }
//        };

//        $scope.ClearFilter = function (event, fieldName, isClear) {
//            event.stopPropagation();

//            if (isClear && $scope.columnFilters && $scope.columnFilters[fieldName]) {
//                const filter = $scope.columnFilters[fieldName];
//                filter.searchText = '';
//                filter.minValue = null;
//                filter.maxValue = null;
//                filter.startDate = null;
//                filter.endDate = null;
//                filter.selectAll = false;
//                filter.selected = {};
//            }

//            $scope.updateColumnOptions(fieldName); // refresh options
//            $scope.updatePagination();
//        };

//        $scope.updateColumnOptions = function (fieldName) {
//            const filteredData = $scope.data.filter(row => {
//                return $scope.columns.every(col => {
//                    const currentField = col.FieldName;
//                    if (currentField === fieldName) return true;
//                    const filter = $scope.columnFilters[currentField];
//                    const value = row[currentField];

//                    if (col.DataType === 'date' && filter.startDate && filter.endDate && value) {
//                        const dateValue = new Date(value);
//                        if (dateValue < new Date(filter.startDate) || dateValue > new Date(filter.endDate)) return false;
//                    }
//                    if (col.DataType === 'number') {
//                        if (filter.minValue != null && value < filter.minValue) return false;
//                        if (filter.maxValue != null && value > filter.maxValue) return false;
//                    }
//                    if (filter.equalValue != null && value !== filter.equalValue) return false;
//                    if (Object.keys(filter.selected).length > 0 && !filter.selected[value]) return false;
//                    if (filter.searchText && (!value || value.toString().toLowerCase().indexOf(filter.searchText.toLowerCase()) === -1)) return false;

//                    return true;
//                });
//            });

//            const options = [...new Set(filteredData.map(d => d[fieldName]))];
//            $scope.columnOptionsCache[fieldName] = options;
//        };

//        $scope.initColumnFilterWatch = function () {
//            $scope.columns.forEach(col => {
//                const fieldName = col.FieldName;

//                $scope.$watch(() => {
//                    const filter = $scope.columnFilters[fieldName];
//                    return [
//                        filter.searchText,
//                        filter.minValue,
//                        filter.maxValue,
//                        filter.startDate,
//                        filter.endDate,
//                        filter.equalValue,
//                        JSON.stringify(filter.selected)
//                    ];
//                }, function (newVal, oldVal) {
//                    // อัปเดต options ของ column อื่นๆ ยกเว้นตัวที่ filter อยู่
//                    $scope.columns.forEach(otherCol => {
//                        const otherField = otherCol.FieldName;
//                        if (otherField !== fieldName) {
//                            $scope.updateColumnOptions(otherField);
//                        }
//                    });
//                }, true);
//            });
//        };
//        $scope.setupFilters = function () {
//            $scope.columnFilters = {};
//            $scope.columnOptionsCache = {};

//            $scope.columns.forEach(col => {
//                $scope.columnFilters[col.FieldName] = {
//                    searchText: '',
//                    minValue: null,
//                    maxValue: null,
//                    startDate: null,
//                    endDate: null,
//                    equalValue: null,
//                    selected: {},
//                    selectAll: false
//                };
//            });

//            $scope.initColumnFilterWatch(); // <--- ใส่ตรงนี้
//        };

//        $scope.initColumnFilterWatch();
 
//        $scope.applyFilter = function (event, fieldName) {

//            console.log(event);
//            console.log(fieldName);

//            event.stopPropagation();
//            $scope.updatePagination();
//        };

//        $scope.closeDropdown = function (event) {
//            event.stopPropagation();
//            if ($scope.activeDropdown) {
//                $scope.activeDropdown.classList.remove('show');
//                $scope.activeDropdown = null;
//            }
//        };






//        $scope.updatePagination = function () {
//            const filteredData = $scope.data.filter($scope.customColumnFilter);
//            $scope.totalPages = Math.max(Math.ceil(filteredData.length / $scope.itemsPerPage), 1);
//            if ($scope.currentPage > $scope.totalPages) $scope.currentPage = $scope.totalPages;
//        };

//        $scope.getPaginatedData = function () {
//            const filteredData = $scope.data.filter($scope.customColumnFilter);
//            $scope.totalPages = Math.max(Math.ceil(filteredData.length / $scope.itemsPerPage), 1);
//            const start = ($scope.currentPage - 1) * $scope.itemsPerPage;
//            return filteredData.slice(start, start + $scope.itemsPerPage);
//        };

//        $scope.goToPage = function (page) {
//            if (page >= 1 && page <= $scope.totalPages) {
//                $scope.currentPage = page;
//            }
//        };

//        $scope.DataRow = {};
//        $scope.openModal = function (row) {
//            $scope.DataRow = angular.copy(row); // ป้องกันไม่ให้แก้ไข object หลักโดยตรง

//            // แปลง date เฉพาะที่จำเป็น
//            ['SewStart', 'SewAssembly', 'SewFinish', 'ShipDate', 'PSRDate'].forEach(function (key) {
//                if ($scope.DataRow[key]) {
//                    $scope.DataRow[key] = new Date($scope.DataRow[key]);
//                }
//            });

//            // โหลด Line dropdown (async)
//            $http.post(window.baseUrl + "Home/GetLineSewitems").then(function (response) {
//                $scope.availableLines = response.data;
//            });

//            // เปิด modal
//            $('#detailModal').modal('show');
//        };

//        $scope.selectedRowIndex = null;
//        $scope.openModalMat = function (row, ColumsName) {

//            var index = $scope.getPaginatedData().indexOf(row);
//            $scope.selectedRowIndex = index;

//            $http.post(window.baseUrl + "Sewing/GetMatrData", {
//                ypso: row.OrderNo,
//                TypeName: ColumsName

//            }).then(function (response) {
//                $scope.MathDataList = response.data;
//            });


//            // เปิด modal
//            $('#MatrModal').modal('show');
//        };

//        $scope.openModalAlls = function (row) {

//            console.log(row);

//            //var index = $scope.getPaginatedData().indexOf(row);
//            //$scope.selectedRowIndex = index;

//            $http.post(window.baseUrl + "Sewing/GetAllMatrData", {
//                ypso: row[0].OrderNo

//            }).then(function (response) {
//                $scope.MathDataList = response.data;
//            });


//            // เปิด modal
//            $('#MatrModal').modal('hide');
//            $('#MatrModals').modal('show');
//        };

//        $scope.UpdateSewingPlan = function (DataRow, EmpNo) {
//            $scope.currentUser = EmpNo;
//            $http.post(window.baseUrl + 'Sewing/QueSewingDataById', { dataid: DataRow.Id }).then(function (response) {
//                const original = response.data;

//                angular.forEach(original, function (value, key) {
//                    let originalValue = value;
//                    let newValue = DataRow[key];
//                    function isDate(val) {
//                        return !isNaN(Date.parse(val));
//                    }

//                    // ถ้า value หรือ newValue เป็นวันที่
//                    if (isDate(originalValue) && isDate(newValue)) {
//                        const d1 = new Date(originalValue);
//                        const d2 = new Date(newValue);

//                        // เปรียบเทียบแค่ yyyy-mm-dd โดยไม่สนเวลา
//                        const date1 = d1.toISOString().split('T')[0];
//                        const date2 = d2.toISOString().split('T')[0];

//                        if (date1 !== date2) {
//                            changes.push({
//                                ChangeDetail: ` Old: ${originalValue}, New: ${newValue} `,
//                                CreateBy: $scope.currentUser || "unknown",
//                                CreateDate: new Date().toISOString(),
//                                Field: key,
//                                RefId: DataRow.Id,
//                                Remark: 'UpdateMasterSewingPlan',
//                                TypeProgram: 'MasterSewingPlanClone'
//                            });
//                        }

//                        return; // ข้าม angular.equals
//                    }

//                    // ถ้าไม่ใช่วันที่ ใช้ angular.equals ปกติ
//                    if (!angular.equals(originalValue, newValue)) {
//                        changes.push({
//                            ChangeDetail: ` Old: ${originalValue}, New: ${newValue} `,
//                            CreateBy: $scope.currentUser || "unknown",
//                            CreateDate: new Date().toISOString(),
//                            Field: key,
//                            RefId: DataRow.Id,
//                            Remark: 'UpdateMasterSewingPlan',
//                            TypeProgram: 'MasterSewingPlanClone'
//                        });
//                    }
//                });

//                $scope.SaveLogJob(changes);
//            });

//            $http.post(window.baseUrl + 'Sewing/MasterSewingUpdate', { DataRows: DataRow, EmpCode: EmpNo }).then(function (response) {
//                $scope.data = response.data;
//                Swal.fire({
//                    title: "Update data successfully!",
//                    icon: "success"
//                }).then((result) => {
//                    if (result.isConfirmed) {
//                        location.reload(); // รีเฟรชหน้า
//                    }
//                });
//                $('#detailModal').modal('hide');
//            });

//        };
//        $scope.SaveLogJob = function (changes) {
//            $http.post(window.baseUrl + 'Sewing/SaveMasterPlanLog', { LogPlan: changes }).then(function (response) {
//                $scope.SaveLogID = response.data;
//            });
//        }
//        $scope.DeleteSewingPlan = function (DataRow, EmpNos) {
//            $http.post(window.baseUrl + 'Sewing/DeleteSewingPlans', { ById: DataRow.Id, EmpNo: EmpNos }).then(function (response) {
//                $scope.Deldata = response.data;
//            });
//            const changes = [];
//            changes.push({
//                ChangeDetail: `DeleteId : ${DataRow.Id} , OrderNo: ${DataRow.OrderNo} `,
//                CreateBy: EmpNos || "unknown",
//                CreateDate: new Date().toISOString(),
//                Field: 'DeleteOrder',
//                RefId: DataRow.Id,
//                Remark: 'DeleteOrderClone',
//                TypeProgram: 'MasterSewingPlanClone'
//            });

//            $scope.SaveLogJob(changes);

//            Swal.fire({
//                title: "Delete data successfully!",
//                icon: "success"
//            }).then(() => {
//                window.location.href = window.baseUrl + 'Sewing/MasterSewingClone?EmpNo=' + EmpNos + '&QueId=0'; // redirect หลังแสดง popup
//            });
//        }

//        $scope.calculateStickyLeftPositions = function () {
//            $timeout(function () {
//                const headers = document.querySelectorAll('thead th');
//                headers.forEach(function (th, index) {
//                    if (index < 3) {
//                        const width = th.offsetWidth;
//                        if (index === 1) document.documentElement.style.setProperty('--col1-width', width + 'px');
//                        if (index === 2) document.documentElement.style.setProperty('--col2-width', width + 'px');
//                    }
//                });
//            }, 200);
//        };
//        $scope.resetFilters = function () {
//            $scope.columns.forEach(col => {
//                $scope.columnFilters[col.FieldName] = {
//                    searchText: '',
//                    selected: {},
//                    logic: 'AND',
//                    selectAll: true,
//                    startDate: null,
//                    endDate: null,
//                    minValue: null,
//                    maxValue: null,
//                    equalValue: null
//                };
//            });
//        };
//        $scope.getFilteredSums = function () {
//            const filtered = $scope.data.filter($scope.customColumnFilter);

//            const numberFields = $scope.columns
//                .filter(col => col.DataType === 'number' && col.ColumnsVisible)
//                .map(col => col.FieldName);

//            const sums = {};
//            numberFields.forEach(field => sums[field] = 0);

//            // ใช้ Set เพื่อเก็บ OrderNo ที่ไม่ซ้ำ
//            const uniqueOrderNos = new Set();

//            filtered.forEach(row => {
//                numberFields.forEach(field => {
//                    const value = parseFloat(row[field]);
//                    sums[field] += isNaN(value) ? 0 : value;
//                });

//                // เพิ่ม OrderNo ที่ไม่ซ้ำเข้า Set
//                if (row.OrderNo) {
//                    uniqueOrderNos.add(row.OrderNo);
//                }
//            });

//            // จำนวนรายการทั้งหมดที่ผ่านการกรอง
//            sums.totalRows = filtered.length;

//            // จำนวน OrderNo ที่ไม่ซ้ำ
//            sums.uniqueOrderNoCount = uniqueOrderNos.size;

//            return sums;
//        };


//        $scope.getFilteredWipValues = function () {
//            const filtered = $scope.data.filter($scope.customColumnFilter);

//            let totalMatch = 0;
//            let totalOutput = 0;
//            let totalSewing = 0;

//            filtered.forEach(row => {
//                const match = parseFloat(row.Match);
//                const output = parseFloat(row.Out);
//                const sewing = parseFloat(row.Sew);

//                totalMatch += isNaN(match) ? 0 : match;
//                totalOutput += isNaN(output) ? 0 : output;
//                totalSewing += isNaN(sewing) ? 0 : sewing;
//            });

//            return {
//                WipSuper: totalMatch - totalOutput,
//                WipSew: totalOutput - totalSewing
//            };
//        };

//        $scope.GenClonePlan = function () {
//            Swal.fire({
//                title: 'Do you want to clone the data?',
//                icon: 'question',
//                showCancelButton: true,
//                confirmButtonText: 'Yes',
//                cancelButtonText: 'No'
//            }).then((result) => {
//                if (result.isConfirmed) {
//                    $http.post(window.baseUrl + "Sewing/GetRunJob").then(function (response) {
//                        $scope.data = response.data;



//                        if ($scope.data.length == 0) {
//                            changes.push({
//                                ChangeDetail: ` 'Clone1', New: 'Clone1' `,
//                                CreateBy: $scope.emplist.Id || "unknown",
//                                CreateDate: new Date().toISOString(),
//                                Field: 'CloneId',
//                                RefId: '1',
//                                Remark: 'CloneDataAutoToManual',
//                                TypeProgram: 'CloneMasterSewingPlan'
//                            });

//                            $scope.SaveLogJob(changes);

//                        }
//                        else {


//                            changes.push({
//                                ChangeDetail: ` Old: ${$scope.data[0].CloneId - 1}, New: ${$scope.data[0].CloneId} `,
//                                CreateBy: $scope.emplist.Id || "unknown",
//                                CreateDate: new Date().toISOString(),
//                                Field: 'CloneId',
//                                RefId: $scope.data[0].CloneId,
//                                Remark: 'CloneDataAutoToManual',
//                                TypeProgram: 'CloneMasterSewingPlan'
//                            });
//                            $scope.SaveLogJob(changes);

//                        }

//                        Swal.fire({
//                            title: "Clone MasterSewingPlan successfully!",
//                            icon: "success",
//                            timer: 2000, // แสดง 2 วินาที
//                            showConfirmButton: false
//                        }).then(() => {
//                            location.reload();
//                        });


//                    });
//                }
//            });
//        };
//        $scope.getDateStatusClass = function (dateStr) {
//            if (!dateStr) return '';

//            var today = new Date();
//            var targetDate = new Date(dateStr);

//            today.setHours(0, 0, 0, 0);
//            targetDate.setHours(0, 0, 0, 0);

//            var timeDiff = targetDate - today;
//            var dayDiff = timeDiff / (1000 * 3600 * 24);

//            if (dayDiff < 0) {
//                return 'bg-danger text-dark'; // สีแดง + กระพริบ
//            } else if (dayDiff <= 7) {
//                return 'bg-warning text-dark'; // สีเหลือง
//            } else {
//                return 'btn-successs text-dark'; // ปกติ
//            }
//        };

//        $scope.getStatusClass = function (statusOrDate) {
//            // เช็คว่า input เป็นวันหรือไม่
//            if (Object.prototype.toString.call(statusOrDate) === '[object Date]' || !isNaN(Date.parse(statusOrDate))) {
//                var inputDate = new Date(statusOrDate);
//                var today = new Date();
//                // ล้างเวลาออกเพื่อเปรียบเทียบเฉพาะวันที่
//                today.setHours(0, 0, 0, 0);
//                inputDate.setHours(0, 0, 0, 0);

//                if (inputDate < today) {
//                    return 'text-danger'; // สีแดง ถ้าน้อยกว่าวันปัจจุบัน
//                } else if (inputDate > today) {
//                    return 'text-info'; // สีฟ้าอ่อน ถ้ามากกว่าวันปัจจุบัน
//                } else {
//                    return ''; // ไม่มี class ถ้าเป็นวันเดียวกัน
//                }
//            }
//            // เช็คสถานะ
//            if (statusOrDate === 'Finished') {
//                return 'btn-successs'; // แก้ 'btn-successs' เป็น 'btn-success'
//            } else if (statusOrDate === 'Waiting') {
//                return 'btn-warnings'; // แก้ 'btn-warnings' เป็น 'btn-warning'
//            } else {
//                return 'text-danger';
//            }
//        };
//        $scope.copyRow = function (row) {
//            const visibleCols = $scope.columns.filter(col => col.ColumnsVisible);
//            const rowText = visibleCols.map(col => row[col.FieldName] || '').join('\t');

//            if (navigator.clipboard && navigator.clipboard.writeText) {
//                navigator.clipboard.writeText(rowText).then(function () {
//                    alert("Row copied to clipboard!");
//                }).catch(function (err) {
//                    alert("Failed to copy: " + err);
//                });
//            } else {
//                // Fallback for older browsers
//                const textarea = document.createElement("textarea");
//                textarea.value = rowText;
//                textarea.style.position = "fixed";  // ป้องกัน scroll jump
//                textarea.style.opacity = 0;
//                document.body.appendChild(textarea);
//                textarea.focus();
//                textarea.select();
//                try {
//                    const successful = document.execCommand("copy");
//                    if (successful) {
//                        alert("Row copied to clipboard!");
//                    } else {
//                        alert("Copy command failed.");
//                    }
//                } catch (err) {
//                    alert("Oops! Unable to copy.");
//                }
//                document.body.removeChild(textarea);
//            }
//        };
//        $scope.copyFilteredRows = function () {
//            const filteredData = $scope.getPaginatedData().filter($scope.customColumnFilter);
//            const visibleCols = $scope.columns.filter(col => col.ColumnsVisible);

//            if (filteredData.length === 0) {
//                alert("No data to copy.");
//                return;
//            }

//            // สร้าง header
//            const headers = visibleCols.map(col => col.DisplayName || col.FieldName).join('\t');

//            // สร้างข้อมูลแถว
//            const rows = filteredData.map(row =>
//                visibleCols.map(col => row[col.FieldName] || '').join('\t')
//            );

//            // รวม header + rows
//            const fullText = [headers, ...rows].join('\n');

//            // ใช้ Clipboard API หากรองรับ
//            if (navigator.clipboard && navigator.clipboard.writeText) {
//                navigator.clipboard.writeText(fullText).then(function () {
//                    alert("Filtered rows copied to clipboard!");
//                }).catch(function (err) {
//                    alert("Failed to copy: " + err);
//                });
//            } else {
//                // Fallback สำหรับเบราว์เซอร์เก่า
//                const textarea = document.createElement("textarea");
//                textarea.value = fullText;
//                textarea.style.position = "fixed";
//                textarea.style.opacity = 0;
//                document.body.appendChild(textarea);
//                textarea.focus();
//                textarea.select();
//                try {
//                    const successful = document.execCommand("copy");
//                    if (successful) {
//                        alert("Filtered rows copied to clipboard!");
//                    } else {
//                        alert("Copy command failed.");
//                    }
//                } catch (err) {
//                    alert("Oops! Unable to copy.");
//                }
//                document.body.removeChild(textarea);
//            }
//        };
//        $scope.exportToPDF = function () {
//            const filteredData = $scope.getPaginatedData().filter($scope.customColumnFilter);
//            const visibleCols = $scope.columns.filter(col => col.ColumnsVisible);
//            const headers = visibleCols.map(col => col.DisplayName || col.FieldName);
//            const rows = filteredData.map(row => {
//                return visibleCols.map(col => row[col.FieldName]);
//            });

//            const { jsPDF } = window.jspdf;
//            const doc = new jsPDF({ orientation: "landscape" }); // ตั้งค่าหน้าเป็นแนวนอน
//            doc.autoTable({
//                head: [headers],
//                body: rows,
//                styles: { fontSize: 8 },
//                margin: { top: 20 }
//            });
//            doc.save('FilteredData.pdf');
//        };
//        $scope.exportToExcel = function () {
//            const filteredData = $scope.data.filter($scope.customColumnFilter); // ใช้ข้อมูลทั้งหมด ไม่ใช่เฉพาะหน้าปัจจุบัน
//            const exportData = filteredData.map(row => {
//                const obj = {};
//                $scope.columns.forEach(col => {
//                    if (col.ColumnsVisible) {
//                        let value = row[col.FieldName];

//                        // ตรวจสอบว่าเป็นวันที่หรือไม่
//                        if (value && typeof value === 'string' && value.match(/^\d{4}-\d{2}-\d{2}T/)) {
//                            const date = new Date(value);
//                            value = date.toLocaleDateString('en-GB'); // รูปแบบ dd/mm/yyyy
//                        }

//                        obj[col.DisplayName || col.FieldName] = value;
//                    }
//                });
//                return obj;
//            });


//            const worksheet = XLSX.utils.json_to_sheet(exportData);
//            const workbook = XLSX.utils.book_new();
//            XLSX.utils.book_append_sheet(workbook, worksheet, "MasterUPStream");

//            const now = new Date();
//            const yyyymmdd = now.getFullYear().toString() +
//                String(now.getMonth() + 1).padStart(2, '0') +
//                String(now.getDate()).padStart(2, '0');

//            XLSX.writeFile(workbook, "MasterSewingPlan_" + yyyymmdd + ".xlsx");
//        };
//        function blinkEffect(element) {
//            setInterval(() => {
//                element.style.backgroundColor = (element.style.backgroundColor === 'red') ? 'white' : 'red';
//            }, 1000);
//        }
//        // ใช้กับทุก element ที่มี ShipDate เป็นอนาคต
//        document.querySelectorAll('.blink-background').forEach(el => blinkEffect(el));



//        $scope.QuerySewDate = function (Rows) {
//            console.log(Rows);


//            $http.post(window.baseUrl + 'Sewing/CalculateDate', {
//                startDate: Rows.SewStart,
//                days: Rows.SewDays
//            })
//                .then(function (response) {
//                    $scope.CalcDate = response.data;
//                    console.log($scope.CalcDate);


//                    //$scope.TotalSew = new Date(new Date($scope.CalcDate).getTime() + ($scope.CalcDate.Item2 * 24 * 60 * 60 * 1000));

//                    $scope.TotalAssembly = new Date(new Date($scope.CalcDate.Item3).getTime() + (2 * 24 * 60 * 60 * 1000));
//                    $scope.TotalSew = new Date(new Date($scope.CalcDate.Item1).getTime());


//                    $scope.DataRow.SewAssembly = $scope.TotalAssembly;
//                    $scope.DataRow.SewFinish = $scope.TotalSew;

//                });

//        }

//        $scope.isDateLessThanToday = function (status) {
//            var date = new Date(status);
//            var today = new Date();
//            // ตรวจสอบว่า status เป็นวันที่ที่ valid และน้อยกว่าวันนี้
//            return !isNaN(date) && date < today;
//        };

//        $scope.isValidDate = function (date) {
//            const parsed = new Date(date);
//            return !isNaN(parsed.getTime());
//        };




//        $scope.reorderRows = function (newOrder) {
//            // Logic to reorder rows based on the new order
//            console.log("Rows reordered: ", newOrder);
//            // Update scope data or backend accordingly
//        };


//        $scope.highlightConfig = {
//            type: 'column', // 'column' หรือ 'row'
//            column: '',
//            rowIndex: null,
//            color: '#ffff99'
//        };

//        $scope.columnHighlightMap = {}; // { FieldName: Color }
//        $scope.rowHighlightMap = {};    // { RowIndex: Color }

//        $scope.applyHighlight = function () {
//            if ($scope.highlightConfig.type === 'column' && $scope.highlightConfig.column && $scope.highlightConfig.color) {
//                $scope.columnHighlightMap[$scope.highlightConfig.column] = $scope.highlightConfig.color;
//            } else if ($scope.highlightConfig.type === 'row' && $scope.highlightConfig.rowIndex !== null && $scope.highlightConfig.color) {
//                $scope.rowHighlightMap[$scope.highlightConfig.rowIndex] = $scope.highlightConfig.color;
//            }
//        };

//        $scope.removeHighlight = function () {
//            if ($scope.highlightConfig.type === 'column' && $scope.highlightConfig.column) {
//                delete $scope.columnHighlightMap[$scope.highlightConfig.column];
//            } else if ($scope.highlightConfig.type === 'row' && $scope.highlightConfig.rowIndex !== null) {
//                delete $scope.rowHighlightMap[$scope.highlightConfig.rowIndex];
//            }
//        };


//        $scope.summaryWipData = [];

//        $scope.openWipSummary = function () {
//            $http.post(window.baseUrl + 'Sewing/GetSummaryWip')
//                .then(function (response) {
//                    $scope.summaryWipData = response.data;
//                    //$('#wipSummaryModal').modal('show');

//                    // สร้างกราฟหลังจากได้ข้อมูล
//                    setTimeout(function () {
//                        renderWipChart($scope.summaryWipData);
//                        $('#wipSummaryModal').modal('show');
//                    }, 100);
//                }, function (error) {
//                    alert("Failed to load WIP summary.");
//                });
//        };


//        function renderWipChart(data) {
//            const ctx = document.getElementById('wipChart').getContext('2d');
//            if (window.wipChartInstance) {
//                window.wipChartInstance.destroy(); // ลบ chart เก่าก่อนวาดใหม่
//            }

//            window.wipChartInstance = new Chart(ctx, {
//                type: 'bar',
//                data: {
//                    labels: data.map(x => x.Line),
//                    datasets: [
//                        {
//                            label: 'WIP Super',
//                            data: data.map(x => x.WIPSuper),
//                            backgroundColor: 'rgba(54, 162, 235, 0.7)'
//                        },
//                        {
//                            label: 'WIP Sew',
//                            data: data.map(x => x.WIPSew),
//                            backgroundColor: 'rgba(255, 159, 64, 0.7)'
//                        }
//                    ]
//                },
//                options: {
//                    responsive: true,
//                    plugins: {
//                        legend: { position: 'top' },
//                        title: { display: true, text: 'WIP Summary by Line' }
//                    },
//                    scales: {
//                        y: {
//                            beginAtZero: true
//                        }
//                    }
//                }
//            });
//        }

//        $scope.isNegativeOrDashBL = function (col, value) {
//            return col.FieldName.startsWith('BL') && (value === '-' || (parseFloat(value) < 0));
//        };

//        $scope.isDragging = false;
//        let startX, scrollLeft;

//        $scope.startDrag = function (event) {
//            $scope.isDragging = true;
//            startX = event.pageX - event.currentTarget.offsetLeft;
//            scrollLeft = event.currentTarget.scrollLeft;
//        };

//        $scope.doDrag = function (event) {
//            if (!$scope.isDragging) return;
//            event.preventDefault();
//            const x = event.pageX - event.currentTarget.offsetLeft;
//            const walk = (x - startX) * 2.0; // ปรับค่าความเร็วของ Drag
//            event.currentTarget.scrollLeft = scrollLeft - walk;
//        };


//        $scope.allowedNames = ['Thanet', 'YUNG'];

//        $scope.isAllowed = function (name) {
//            return $scope.allowedNames.includes(name);
//        };

//        // เปิด Modal
//        $scope.openColumnManager = function () {
//            $('#columnManagerModal').modal('show');
//        };

//        // ตัวเลือก sortable
//        $scope.sortableOptions = {
//            axis: 'y',
//            containment: 'parent',
//            cursor: 'move',
//            handle: '.handle',
//            update: function (e, ui) {
//                console.log('Columns reordered:', $scope.columns);
//            }
//        };


   

//        $scope.initColumns = function () {
       
//            const key = 'columns_' + $scope.currentUser;
//            const savedCols = localStorage.getItem(key);
//            if (savedCols) {
//                $scope.columns = JSON.parse(savedCols);
//                $scope.columns.forEach(col => {
//                    if (!col.ColumnsName) col.ColumnsName = col.FieldName;
//                });
//            } else {
//                $scope.columns = angular.copy($scope.columns);
//            }
//        };


//        // ✅ บันทึกการตั้งค่า
//        $scope.saveColumnSettings = function () {
//            const key = 'columns_' + $scope.currentUser;
//            localStorage.setItem(key, JSON.stringify($scope.columns));
//            alert('✅ บันทึกการตั้งค่าคอลัมน์ของผู้ใช้ ' + $scope.currentUser + ' แล้ว');
//            $('#columnManagerModal').modal('hide');
//        };

//        // ✅ ล้างค่าที่บันทึก
//        $scope.resetColumnSettings = function () {
//            const key = 'columns_' + $scope.currentUser;
//            localStorage.removeItem(key);
//            $scope.columns = angular.copy($scope.columns);
//            alert('❌ ล้างค่าคอลัมน์ของ ' + $scope.currentUser + ' แล้ว');
//            };


//            // DAO 12062025---------------------------------------------------------------------------

//            // Sample data
//            $scope.planningRequests = [
//                { id: 1, orderNo: 'PR-2025-001', date: '2025-06-01' },
//                { id: 2, orderNo: 'PR-2025-002', date: '2025-06-05' },
//                { id: 3, orderNo: 'PR-2025-003', date: '2025-06-08' }
//            ];
//            $scope.materials = {
//                //1: [...],
//                //2: [...],
//                //3: [...]
//            };

//            // Default selection
//            $scope.selectedRequest = $scope.planningRequests[0];

//            // Requests grid configuration
//            $scope.requestsGridOptions = {
//                enableFiltering: true,
//                enableRowSelection: true,
//                enableFullRowSelection: true,
//                multiSelect: false,
//                columnDefs: [
//                    {
//                        name: '##',
//                        width: 50,
//                        enableFiltering: false,
//                        cellTemplate:
//                            '<div class="ui-grid-cell-contents">' +
//                            '{{grid.renderContainers.body.visibleRowCache.indexOf(row)+1}}' +
//                            '</div>'
//                    },
//                    { field: 'orderNo', displayName: 'Order No.' },
//                    { field: 'date', displayName: 'Date' }
//                ],
//                data: $scope.planningRequests,
//                onRegisterApi: function (gridApi) {
//                    gridApi.selection.on.rowSelectionChanged($scope, function (row) {
//                        $scope.selectedRequest = row.entity;
//                        $scope.materialsGridOptions.data =
//                            $scope.materials[$scope.selectedRequest.id] || [];
//                    });
//                    // เลือกแถวแรกโดยอัตโนมัติ
//                    gridApi.selection.selectRow($scope.planningRequests[0]);
//                }
//            };

//            // Materials grid configuration
//            $scope.materialsGridOptions = {
//                enableFiltering: true,
//                columnDefs: [
//                    { field: 'name', displayName: 'Material' },
//                    { field: 'supplier', displayName: 'Supplier' },
//                    { field: 'quantity', displayName: 'Qty', type: 'number' },
//                    {
//                        field: 'status',
//                        displayName: 'Status',
//                        enableFiltering: false,
//                        cellTemplate:
//                            '<div class="ui-grid-cell-contents">' +
//                            '<span class="badge" ' +
//                            'ng-class="{\'badge-inprocess\': row.entity.status==\'In Process PO\', \'badge-waiting\': row.entity.status==\'Waiting\'}">' +
//                            '{{row.entity.status}}' +
//                            '</span>' +
//                            '</div>'
//                    }
//                ],
//                data: $scope.materials[$scope.selectedRequest.id]
//            };

//            // --- จบโค้ดภายใน controller ---
        








//        }]);

