//myApp.controller('mainController',['$rootScope', '$scope', '$http', '$window', '$interval', '$filter', '$timeout',
//    function ($rootScope, uiGridConstants, $scope, $http, $window, $interval, $filter, $timeout) {
// 2) ลงทะเบียน controller บน MainApp
myApp.controller('mainController', [
    '$rootScope',
    '$scope',
    '$http',
    '$window',
    '$interval',
    '$filter',
    '$timeout',
    function (
        $rootScope,
        $scope,
        $http,
        $window,
        $interval,
        $filter,
        $timeout
    ) {

        $scope.EmpDetails = {
            EmpNo: '',
            EmpPass: ''
        };


        //TonDev
        $scope.SaveLogin = function (EmpNoData) {

            if (!EmpNoData || !EmpNoData.EmpNo || !EmpNoData.EmpPass) {
                Swal.fire({ icon: 'error', title: 'Login', text: 'Please enter both Employee No and Password' });
                return;
            }
            else {
                $http.post(window.baseUrl + 'Home/checkUser', {
                    Emp_EmpNo: EmpNoData.EmpNo,
                    Emp_Pass: EmpNoData.EmpPass
                })
                    .then(function (response) {

                        $scope.listlogin = response.data;


                        if ($scope.listlogin.Success == true) {
                            window.location.href = window.baseUrl + "Home/RatioDocument?EmpNo=" + encodeURIComponent(response.data.UserId);
                        }
                        else {
                            Swal.fire({
                                icon: 'Error',
                                title: 'Error',
                                text: 'Please Username or Password again!'
                            });
                        }
                    });
            }

  
        };


        //$scope.SaveLogin = function (user, pass) {

        //    console.log(user)

        //    $http.post(window.baseUrl + 'Home/checkUser', {
        //        user: user,
        //        pass: pass
        //    })
        //        .then(function (response) {


        //            if (response.data.success) {
        //                $window.location.href = window.baseUrl + 'Home/POMain';

        //            } else {

        //                Swal.fire({
        //                    icon: 'error',
        //                    title: 'Username && Password',
        //                    text: 'Username or Password Invalid!'
        //                });
        //            }
        //        }, function (error) {

        //            Swal.fire({
        //                icon: 'Error',
        //                title: 'Error',
        //                text: 'Please Username or Password again!'
        //            });
        //        });
        //};
        $scope.gotoDemoPage = function (docNo) {
            // ส่งไปหน้าใหม่ พร้อมพารามิเตอร์ docno
            $window.location.href = window.baseUrl + 'Home/TechpackDemo?docno=' + encodeURIComponent(docNo);
        };
        //Swal.fire({
        //    icon: 'error',
        //    title: 'Username && Password',
        //    text: 'Username or Password Invalid!'
        //});



        $scope.ClearData = function () { location.reload(); };
        $scope.YMTHomeData = function (EmpNo) {
            $http.post(window.baseUrl + 'Home/GetEmployee',
                {
                    EmployeeNo: EmpNo
                }).then(function (res) {
                    $scope.emplist = res.data;
                });
        }

        $scope.GetMainSystem = function (EmpNo) {
            $http.post(window.baseUrl + 'Home/GetEmployee',
                {
                    EmployeeNo: EmpNo
                }).then(function (res) {
                    $scope.emplist = res.data;
                });
        }

        $scope.gotoLoginPage = function () {
           
            $window.location.href = window.baseUrl + 'Home/LogOff';
        };
      
        $scope.gotoDemoPage = function (docNo,userLogin) {
           
            /* $window.location.href = window.baseUrl + 'Home/TechpackDemo?docno=' + encodeURIComponent(docNo);*/
            const url = window.baseUrl + 'Home/TechpackDemo?docno=' + encodeURIComponent(docNo) + '&user=' + encodeURIComponent(userLogin);
            $window.location.href = url;
        };

        $scope.userLogin = "";

        $scope.initUserLogin = function () {
            const params = new URLSearchParams(window.location.search);
            const user = params.get('user');

            if (user) {
                $scope.userLogin = user;
            }
        };

    

            /* 11062025 TEST*/

            // 1. Your sample data
            $scope.planningRequests = [
                { id: 1, orderNo: 'PR-2025-001', date: '2025-06-01' },
                { id: 2, orderNo: 'PR-2025-002', date: '2025-06-05' },
                { id: 3, orderNo: 'PR-2025-003', date: '2025-06-08' }
            ];
            $scope.materials = {
                1: [
                    { name: 'Cotton Fabric', supplier: 'Supplier A', quantity: 500, status: 'In Process PO' },
                    { name: 'Polyester Thread', supplier: 'Supplier A', quantity: 2000, status: 'Waiting' },
                    { name: 'Tracing Paper', supplier: 'Supplier C', quantity: 300, status: 'Waiting' },
                    { name: 'Zipper Tape', supplier: 'Supplier B', quantity: 150, status: 'In Process PO' }
                ],
                2: [
                    { name: 'Nylon Zipper', supplier: 'Supplier D', quantity: 300, status: 'In Process PO' },
                    { name: 'Buttons', supplier: 'Supplier D', quantity: 1000, status: 'Waiting' },
                    { name: 'Lining Fabric', supplier: 'Supplier F', quantity: 150, status: 'Waiting' },
                    { name: 'Ribbon', supplier: 'Supplier D', quantity: 200, status: 'Waiting' }
                ],
                3: [
                    { name: 'Elastic Band', supplier: 'Supplier G', quantity: 400, status: 'In Process PO' },
                    { name: 'Interfacing', supplier: 'Supplier H', quantity: 250, status: 'Waiting' },
                    { name: 'Canvas', supplier: 'Supplier H', quantity: 100, status: 'Waiting' }
                ]
            };

            // 2. Initialize selectedRequest
            $scope.selectedRequest = $scope.planningRequests[0];

            // 3. Grid for Planning Requests
            $scope.requestsGridOptions = {
                enableFiltering: true,
                enableRowSelection: true,
                enableFullRowSelection: true,
                multiSelect: false,
                columnDefs: [
                    {
                        name: '##',
                        width: 50,
                        enableFiltering: false,
                        cellTemplate: '<div class="ui-grid-cell-contents">{{grid.renderContainers.body.visibleRowCache.indexOf(row)+1}}</div>'
                    },
                    { field: 'orderNo', displayName: 'Order No.' },
                    { field: 'date', displayName: 'Date' }
                ],
                data: $scope.planningRequests,
                onRegisterApi: function (gridApi) {
                    // capture API for later use
                    $scope.requestsGridApi = gridApi;
                    // when a row is selected, update selectedRequest & reload materials grid
                    gridApi.selection.on.rowSelectionChanged($scope, function (row) {
                        $scope.selectedRequest = row.entity;
                        $scope.materialsGridOptions.data =
                            $scope.materials[$scope.selectedRequest.id] || [];
                    });
                    // select the first row by default
                    gridApi.selection.selectRow($scope.planningRequests[0]);
                }
            };

            // 4. Grid for Materials of the selected request
            $scope.materialsGridOptions = {
                enableFiltering: true,
                columnDefs: [
                    { field: 'name', displayName: 'Material' },
                    { field: 'supplier', displayName: 'Supplier' },
                    { field: 'quantity', displayName: 'Qty', type: 'number' },
                    {
                        field: 'status',
                        displayName: 'Status',
                        enableFiltering: false,
                        cellTemplate: '\
          <div class="ui-grid-cell-contents">\
            <span class="badge" \
              ng-class="{\
                \'badge-inprocess\': row.entity.status === \'In Process PO\', \
                \'badge-waiting\': row.entity.status === \'Waiting\' \
              }">\
              {{row.entity.status}}\
            </span>\
          </div>'
                    }
                ],
                data: $scope.materials[$scope.selectedRequest.id]
            };







    }]);









