# How to debug a plugin 

## **Debugging the Backend only (not live debug front end)**

Make sure all services have started locally running `planck-cli start`.
There is trick to hit your debugging session from the local installed web app enviroment without having to serve the web-plugin. If this becomes obsolete in the future, please update this part.

### **Using the PPL tool**

* Open your back-end project on VS as a administrator.
* Open the  `launchSettings.json` file and add the following profile:
```json
    "Run with PPL": {
      "commandName": "Executable",
      "executablePath": "C:\\Planck\\planck-tools\\planck-plugin-launcher\\net48\\ppl.exe",
      "commandLineArgs": "--port=12399"
    }
```

* In your Visual-studio, change the profiles runner to `Run with PPL`, rebuild and run the solution.
![Run with PPL Capture](./attachments/ppl_tool.png)

* Launch `http://localhost:9301/swagger/ui/index?url=http://localhost:9301/swagger/docs` and all your plugin calls will be routed to the debugging session.

## **Web live & Backend in debug**
## Proxy to local backend enviroment in debug mode:
 If you would like to start up a local development server, which will  serve shell, compile and serve the web-plugin and proxy to a backend in debug mode, you should:

### Backend

* Build and launch the backend in VS by using the PPL tool as it explaned above.

### FrontEnd
**Via proxy setting with plugin-sdk**

* Open the `web\proxy.conf.sdk.js` available at the root of the template and create a proxy setting for that specific api pointing the `localhost:HttpPort`

```js
module.exports = {
  "/ui/slb-samples-todo/task": { //slb-samples-todo represent the Id todo-plugin
		"target": "http://127.0.0.1:3333/",
		"secure": false
	},
  //if you use the widgets
  "/ui/slb-samples-todo/widgets": {
      target: "http://127.0.0.1:3334/",
      secure: false,
      ws: true,
    },
  "/apis/slb-samples-todo/": { // added for local proxy web api
      target: "http://localhost:12399/",
      pathRewrite: {
        "^/apis/slb-samples-todo": ""
      },
      secure: false,
      ws: true,
    }  
}
```

* and make sure to reference this file in `"sdk:shell:start": "plugin-sdk shell-serve --manifest=../src/Report.Plugin/manifest.json --proxy-config=./proxy.conf.sdk.js"` from the **package.json** file.

* Run in your termninals `npm run start` or run `npm run start:shell` and `npm run web-plugin:only`

* All `/apis/slb-samples-todo/` calls will be routed to the debugging session.
