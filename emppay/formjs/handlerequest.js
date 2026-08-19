/*/*on page load*/
$(document).ready(function () {
    readcartitems();
    $('#ContentPlaceHolder1_ucresetpwd_txtnewpwd').keyup(function () {
        pwdcritiea();
    });
});
/*this function im  using it in grid where delar has an option to click on add*/
function MyJueryFunction(rlang,mcode, catid, mdesc, mid,apt,tw,trim) {

    var qty = $("#txtcount" + mid + "");
    var qty1 = qty.val();
    var tesdes = '';
    if (rlang == 'en') {
        tesdes = 'PLEASE SELECT QUANTITY'
    } else {
        tesdes = 'يرجى اختيار الكمية'
    }
   // alert(qty1);
    if (qty1 == 0) {
        Swal.fire({
            position: 'top-end',
            icon: 'error',
            title: tesdes,
            showConfirmButton: false,
            timer: 2000
        })
    } else {
        saveittocart(rlang,catid, mcode, mdesc, qty1, apt, tw, trim);
    }
};

/*this function im using it to save the model when she/he click on "ADD" button in list*/
function saveittocart(lang,cid, mcode, mdesc, qt, atp, twd, tri) {

    //var uid = $('#ContentPlaceHolder1_uccreaterequest_hdnuid').val();
    //var bpno = $('#ContentPlaceHolder1_uccreaterequest_hdnbpid').val();
    var uid = $('#hdnuid').val();
    var bpno = $('#hdnbpid').val();
    var sdes, ades, ldes
    if (lang == 'ar') {
        sdes = 'تمت إضافة المنتج إلى السلة'
        ades = 'المنتج موجود في السلة'
        ldes = 'يرجى إكمال العملية الحالية. ولتقديم طلب لنوع منتج مختلف، يرجى إنشاء طلب منفصل.'
    } else {
        sdes = 'Item added to cart'
        ades = 'Item already exists in the cart'
        ldes = 'Kindly complete the current transaction process.And to place an order for a different item type, kindly create a separate order'
    }

    // alert(uid +'-'+ bpno)
    if (uid != '' && bpno != '') {
        $.ajax({
            type: 'POST',
            url: '/webrequest.asmx/savetocart',
            data: { catid: cid, userid: uid, bpnumber: bpno, modelcode: mcode, modeldes: mdesc, qty: qt, aspect: atp, tyrewidth: twd, tyrerim: tri},
            dataType: "json",
            success: function (data) {
                //alert(data.rcode);
                var rcode = data.rcode
                var itemcount = data.rtotal
               // alert(data.rtotal);
                if (rcode == 'S') {
                    Swal.fire({
                        position: 'top-end',
                        icon: 'success',
                        title: sdes,
                        showConfirmButton: false,
                        timer: 2000
                    })

                    $("#spanhajee").text(itemcount);

                } else if (rcode == 'A') {
                    Swal.fire({
                        position: 'top-end',
                        icon: 'error',
                        title: ades,
                        showConfirmButton: false,
                        timer: 2000
                    })
                } else if (rcode == 'L') {
                    Swal.fire({
                        position: 'top-end',
                        icon: 'error',
                        title: ldes,
                        showConfirmButton: false,
                        timer: 2000
                    })
                }

                $("#spanhajee").text(itemcount);
            },
            error: function (request, error) {

            }
        });
    }

}

/*this function im using it for checking wither any iemas are on his cart */
function readcartitems() {

    var uid = $('#hdnuid').val();
    var bpno = $('#hdnbpid').val();

    // alert(uid +'-'+ bpno)
    if (uid != '' && bpno != '') {
        $.ajax({
            type: 'POST',
            url: '/webrequest.asmx/readcartitems',
            data: { userid: uid, bpnumber: bpno},
            dataType: "json",
            success: function (data) {
                //alert(data.rtotal);
                var rcode = data.rcode
                var itemcount = data.rtotal
                $("#spanhajee").text(itemcount);
            },
            error: function (request, error) {

            }
        });
    }
}

/*WHEN login user will  click mutiple time to avoid it*/

$('#ContentPlaceHolder1_uclogin_btnlnksignin').click(function () {
    var username, pwd
    username = $('#ContentPlaceHolder1_uclogin_txtuserid').val();
    pwd = $('#ContentPlaceHolder1_uclogin_txtuserpwd').val();

    if (username != '' && pwd != '') {
        $('#wait').show();
        $('#ContentPlaceHolder1_uclogin_btnlnksignin').hide();
    }
});

$('#ContentPlaceHolder1_ucforgotpwd_btnlnksignin').click(function () {
    var username, pwd
    username = $('#ContentPlaceHolder1_ucforgotpwd_txtuserid').val();
    if (username != '') {
        $('#wait').show();
        $('#ContentPlaceHolder1_ucforgotpwd_btnlnksignin').hide();
    }

});


$('#ContentPlaceHolder1_ucviewcart_btngencode').click(function () {
    var username, pwd
   // $('#wait').show();
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.block();
    $('#ContentPlaceHolder1_ucviewcart_btngencode').hide();
});

$('#ContentPlaceHolder1_ucviewcart_lnkupdate').click(function () {
    var username, pwd
   // $('#wait').show();
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.block();

    $('#ContentPlaceHolder1_ucviewcart_lnkupdate').hide();
});

$('#ContentPlaceHolder1_ucorderdetailsoileandpaints_btnsalesorder').click(function () {
    var username, pwd
    // $('#wait').show();
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.block();

    $('#ContentPlaceHolder1_ucorderdetailsoileandpaints_btnsalesorder').hide();
});

function hajeeloadbtn() {
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.block();
}

function hajeeloadbtn1() {
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.release();
}

$('#ContentPlaceHolder1_ucorderdetailstires_btnsalesorder').click(function () {
    var username, pwd
    // $('#wait').show();
    var target = document.querySelector("#kt_ecommerce_products_table");
    var blockUI = new KTBlockUI(target);
    blockUI.block();

    $('#ContentPlaceHolder1_ucorderdetailstires_btnsalesorder').hide();
});


function hajee(lang, acode) {
    var tdes = '' 
    //if (acode == '1') {
    //    tdes = 'Password has been successfully changed. Please login with the changed password'
    //}
    //else if (acode == '2') {
    //    tdes =' تم إرسال بريد إلكتروني بالتعليمات الخاصة بإعادة تعيين كلمة المرور الخاصة بك إلى عنوان بريدك الإلكتروني المسجل.'
    //}

    if (lang == 'en') {
        tdes = 'Password has been successfully changed. Please login with the changed password'
    }
    else if (lang == 'ar') {
        tdes = ' تم إرسال بريد إلكتروني بالتعليمات الخاصة بإعادة تعيين كلمة المرور الخاصة بك إلى عنوان بريدك الإلكتروني المسجل.'
    }

    Swal.fire({
        position: 'top-end',
        icon: 'success',
        title: tdes,
        showConfirmButton: false,
        timer: 6000
    })
   
    setInterval(function () { window.location.replace("/" + lang +"/login")}, 3000);

}

function hajeeer(lang, acode) {
    var tdes = ''
    //if (acode == '1') {
    //    tdes = 'An email with the instructions to reset your password is sent to your registered email address.'
    //}
    //else if (acode == '2') {
    //    tdes = 'Password has been successfully changed. Please login with the changed password ar'
    //}


    if (lang == 'en') {
        tdes = 'Looks like something went wrong!Please check with the system admin.'
    }
    else if (lang == 'ar') {
        tdes = 'يبدو أن شيئاً ما قد حدث بشكل خاطئ تمامًا! اسم المستخدم الخاص بك لا يتطابق مع سجلاتنا'
    }

    Swal.fire({
        position: 'top-end',
        icon: 'error',
        title: tdes,
        showConfirmButton: false,
        timer: 6000
    })
}

function pwdcritiea() {
    var inputVal = $("#ContentPlaceHolder1_ucresetpwd_txtnewpwd").val();
    var characterReg = /^\s*[a-zA-Z0-9,\s]+\s*$/;
    if (!characterReg.test(inputVal)) {
        $("#ContentPlaceHolder1_PW_CV_Special").hide()
    }
    else {
        $("#ContentPlaceHolder1_PW_CV_Special").show()
    }
    if ($("#ContentPlaceHolder1_ucresetpwd_txtnewpwd").val().length > 8) {
        $("#ContentPlaceHolder1_ucresetpwd_btnsignin").removeAttr('disabled').removeClass('btn btn-lg fw-bolder bg-light').addClass("btn btn-lg btn-primary fw-bolder");
        $("#ContentPlaceHolder1_PW_CV_Special").hide()
    }
    else {
        $("#ContentPlaceHolder1_PW_CV_Special").show()
        $("#msg-red").addClass("red");
        $("#ContentPlaceHolder1_ucresetpwd_btnsignin").attr("disabled", "disabled")
    }
}
