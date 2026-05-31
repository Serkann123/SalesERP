(function ($) {
    if (!$ || !$.fn.select2 || !$.fn.select2.amd) {
        return;
    }

    // Select2 4.0.13 has no dropdownPosition option — force dropdown below always.
    var AttachBody = $.fn.select2.amd.require("select2/dropdown/attachBody");
    var positionDropdownOriginal = AttachBody.prototype._positionDropdown;

    AttachBody.prototype._positionDropdown = function () {
        positionDropdownOriginal.apply(this, arguments);

        var offset = this.$container.offset();
        var $offsetParent = this.$dropdownParent;

        if ($offsetParent.css("position") === "static") {
            $offsetParent = $offsetParent.offsetParent();
        }

        var parentOffset = { top: 0, left: 0 };

        if (
            $.contains(document.body, $offsetParent[0]) ||
            ($offsetParent[0] && $offsetParent[0].isConnected)
        ) {
            parentOffset = $offsetParent.offset();
        }

        var css = {
            left: offset.left - parentOffset.left,
            top: offset.top + this.$container.outerHeight(false) - parentOffset.top
        };

        this.$dropdown
            .removeClass("select2-dropdown--above")
            .addClass("select2-dropdown--below");
        this.$container
            .removeClass("select2-container--above")
            .addClass("select2-container--below");

        this.$dropdownContainer.css(css);
    };

    function initEntityFormSelect2() {
        $(".select2-searchable").each(function () {
            var $select = $(this);

            if ($select.data("select2")) {
                return;
            }

            var placeholder = $select.data("placeholder") || "Seçiniz";

            $select.select2({
                width: "100%",
                placeholder: placeholder,
                allowClear: false,
                minimumResultsForSearch: 0,
                dropdownParent: $(document.body),
                language: {
                    noResults: function () {
                        return "Sonuç bulunamadı";
                    }
                }
            });
        });
    }

    $(document).ready(initEntityFormSelect2);
})(window.jQuery);
