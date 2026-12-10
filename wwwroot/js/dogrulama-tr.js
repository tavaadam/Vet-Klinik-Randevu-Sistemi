// Hafta 6: jQuery Validation sayi ve aralik kurallarini Turkce ondalik bicimine (120,50 / 1.250,50) uyarlama
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    function trSayiCevir(deger) {
        if (typeof deger === "number") {
            return deger;
        }
        var metin = String(deger).trim();
        if (!/^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(metin)) {
            return NaN;
        }
        return parseFloat(metin.replace(/\./g, "").replace(",", "."));
    }

    function sinirCevir(deger) {
        if (typeof deger === "number") {
            return deger;
        }
        return parseFloat(String(deger).replace(",", "."));
    }

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(trSayiCevir(value));
    };

    $.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) {
            return true;
        }
        var sayi = trSayiCevir(value);
        if (isNaN(sayi)) {
            return false;
        }
        var altSinir = sinirCevir(param[0]);
        var ustSinir = sinirCevir(param[1]);
        return sayi >= altSinir && sayi <= ustSinir;
    };

    $.extend($.validator.messages, {
        number: "Lütfen geçerli bir sayı giriniz (ondalık ayırıcı olarak virgül kullanınız, örn: 120,50)."
    });
})(window.jQuery);
