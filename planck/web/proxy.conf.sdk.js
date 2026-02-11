module.exports = {
  "/ui/slb-acquisition-modbus/*.*": {
    "target": "http://localhost:3333",
    "secure": false
  },
  "/apis/slb-acquisition-modbus": {
    "target": "http://127.0.0.1:12321",
    pathRewrite: {
      "^/apis/slb-acquisition-modbus": ""
    },
    "secure": false,
  },
  "ws": true
}
