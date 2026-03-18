(function (framework, $, window, document, undefined) {
    "use strict";
    $(function () {
    });
    framework.Calculator = function (throwOnDivideByZero) {
        this.throwOnDivideByZero = throwOnDivideByZero === undefined ? true : throwOnDivideByZero;
    };
    framework.Calculator.prototype = (function () {
        var self = this;
        function add(a, b) {
            return a + b;
        }
        function subtract(a, b) {
            return a - b;
        }
        function multiply(a, b) {
            return a * b;
        }
        function divide(a, b) {
            checkDivideByZero(b);
            return a / b;
        }
        function checkDivideByZero(x) {
            if ((x === 0) && self.throwOnDivideByZero) {
                throw new Error("Divide by Zero.");
            }
        }
        return {
            add: add,
            subtract: subtract,
            multiply: multiply,
            divide: divide
        };
    }());
})(window.framework = window.framework || {}, window.jQuery, window, document);