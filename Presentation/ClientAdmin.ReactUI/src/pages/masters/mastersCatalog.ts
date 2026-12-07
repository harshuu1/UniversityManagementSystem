import { MasterModuleConfig } from './MasterResourcePage';

export const MASTER_MODULES: MasterModuleConfig[] = [
  {
    key: 'Role',
    title: 'Roles',
    subtitle: 'Define user roles, assigned users, form rights, and menu access',
    listRoute: '/Role/RoleList',
    detailsRoute: '/Role/RoleDetails',
    listEndpoint: '/roles',
    listMethod: 'POST',
    getByIdEndpoint: '/roles/{id}',
    createEndpoint: '/role',
    updateEndpoint: '/roles',
    deleteEndpoint: '/roles/{id}',
    columns: [
      { key: 'name', title: 'Role Name' },
      { key: 'dashboardProfileName', title: 'Dashboard Profile' }
    ],
    searchFields: [{ name: 'name', label: 'Role Name', controlType: 'Nvarchar' }]
  },
  {
    key: 'AppUser',
    title: 'Users',
    subtitle: 'Manage user accounts, role assignments, 2FA, and data scope',
    listRoute: '/AppUser/AppUserList',
    detailsRoute: '/AppUser/AppUserDetails',
    listEndpoint: '/app-users',
    listMethod: 'POST',
    getByIdEndpoint: '/app-users/{id}',
    createEndpoint: '/app-user',
    updateEndpoint: '/app-users',
    deleteEndpoint: '/app-users/{id}',
    columns: [
      { key: 'firstName', title: 'First Name' },
      { key: 'lastName', title: 'Last Name' },
      { key: 'email', title: 'Email' },
      { key: 'phoneNo', title: 'Phone' },
      { key: 'isActive', title: 'Active' }
    ],
    searchFields: [
      { name: 'firstName', label: 'First Name', controlType: 'Nvarchar' },
      { name: 'email', label: 'Email', controlType: 'Nvarchar' }
    ]
  },
  {
    key: 'AppSetting',
    title: 'App Settings',
    subtitle: 'Application configuration keys and runtime parameters',
    listRoute: '/AppSetting/AppSettingList',
    detailsRoute: '/AppSetting/AppSettingDetails',
    listEndpoint: '/app-settings',
    listMethod: 'POST',
    getByIdEndpoint: '/app-settings/{id}',
    createEndpoint: '/app-setting',
    updateEndpoint: '/app-settings',
    deleteEndpoint: '/app-settings/{id}',
    columns: [
      { key: 'name', title: 'Setting Name' },
      { key: 'value', title: 'Value' }
    ],
    searchFields: [{ name: 'name', label: 'Name', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Application Setting',
        fields: [
          { name: 'name', label: 'Setting Name', controlType: 'Nvarchar', required: true },
          { name: 'value', label: 'Value', controlType: 'Int', required: true },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'PasswordPolicy',
    title: 'Password Policy',
    subtitle: 'Password strength, expiration, and reuse rules',
    listRoute: '/PasswordPolicy/PasswordPolicyList',
    detailsRoute: '/PasswordPolicy/PasswordPolicyDetails',
    listEndpoint: '/password-policies',
    listMethod: 'POST',
    getByIdEndpoint: '/password-policies/{id}',
    createEndpoint: '/password-policy',
    updateEndpoint: '/password-policies',
    deleteEndpoint: '/password-policies/{id}',
    columns: [
      { key: 'duration', title: 'Duration (Days)' },
      { key: 'minLength', title: 'Min Length' },
      { key: 'maxLength', title: 'Max Length' },
      { key: 'lastPassword', title: 'Last Passwords' },
      { key: 'number', title: 'Digits' },
      { key: 'upperCase', title: 'Uppercase' },
      { key: 'lowerCase', title: 'Lowercase' },
      { key: 'specialChar', title: 'Special Chars' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Policy Rules',
        fields: [
          { name: 'duration', label: 'Duration (Days)', controlType: 'Int', required: true },
          { name: 'minLength', label: 'Minimum Length', controlType: 'Int', required: true },
          { name: 'maxLength', label: 'Maximum Length', controlType: 'Int', required: true },
          { name: 'lastPassword', label: 'Password History Count', controlType: 'Int', required: true },
          { name: 'number', label: 'Require Digits', controlType: 'Switches' },
          { name: 'upperCase', label: 'Require Uppercase', controlType: 'Switches' },
          { name: 'lowerCase', label: 'Require Lowercase', controlType: 'Switches' },
          { name: 'specialChar', label: 'Require Special Character', controlType: 'Switches' }
        ]
      }
    ]
  },
  {
    key: 'Notification',
    title: 'Notifications',
    subtitle: 'Configure dashboard alert notifications backed by dynamic queries',
    listRoute: '/Notification/NotificationList',
    detailsRoute: '/Notification/NotificationDetails',
    listEndpoint: '/notifications?isActive=false',
    listMethod: 'POST',
    getByIdEndpoint: '/notifications/{id}',
    createEndpoint: '/notification',
    updateEndpoint: '/notifications',
    deleteEndpoint: '/notifications/{id}',
    columns: [
      { key: 'notificationTitle', title: 'Title' },
      { key: 'queryName', title: 'Dynamic Query' },
      { key: 'startDate', title: 'Start Date' },
      { key: 'formName', title: 'Form' },
      { key: 'reportName', title: 'Report' }
    ],
    searchFields: [{ name: 'notificationTitle', label: 'Title', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Notification Setup',
        fields: [
          { name: 'notificationTitle', label: 'Name / Title', controlType: 'Nvarchar', required: true },
          {
            name: 'predefinedQueryId',
            label: 'Dynamic Query',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'startDate', label: 'Start DateTime', controlType: 'DateTime', required: true },
          { name: 'recurrenceRule', label: 'Recurrence Rule', controlType: 'Nvarchar' },
          {
            name: 'formId',
            label: 'Linked Form',
            controlType: 'DropDown',
            lookupEndpoint: '/form-permissions',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'reportId',
            label: 'Linked Report',
            controlType: 'DropDown',
            lookupEndpoint: '/reports',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'notification', label: 'Notification Content', controlType: 'Richtexteditor', required: true, colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'Link',
    title: 'Quick Links',
    subtitle: 'Manage external or quick internal dashboard links',
    listRoute: '/Link/LinkList',
    detailsRoute: '/Link/LinkDetails',
    listEndpoint: '/links',
    listMethod: 'POST',
    getByIdEndpoint: '/links/{id}',
    createEndpoint: '/link',
    updateEndpoint: '/links',
    deleteEndpoint: '/links/{id}',
    columns: [
      { key: 'name', title: 'Name' },
      { key: 'url', title: 'URL' },
      { key: 'toolTip', title: 'Tooltip' }
    ],
    searchFields: [{ name: 'name', label: 'Name', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Link Details',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          { name: 'url', label: 'URL', controlType: 'Hyperlink', required: true },
          { name: 'toolTip', label: 'Tooltip', controlType: 'Nvarchar', required: true }
        ]
      }
    ]
  },
  {
    key: 'DashboardProfile',
    title: 'Dashboard Profiles',
    subtitle: 'Compose role dashboards with charts, KPIs, notifications, and quick links',
    listRoute: '/DashboardProfile/DashboardProfileList',
    detailsRoute: '/DashboardProfile/DashboardProfileDetails',
    listEndpoint: '/dashboard-profiles',
    listMethod: 'GET',
    getByIdEndpoint: '/dashboard-profile/{id}',
    createEndpoint: '/dashboard-profile',
    updateEndpoint: '/dashboard-profiles',
    deleteEndpoint: '/dashboard-profile/{id}',
    columns: [
      { key: 'name', title: 'Profile Name' },
      { key: 'description', title: 'Description' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Profile & Widgets',
        fields: [
          { name: 'name', label: 'Profile Name', controlType: 'Nvarchar', required: true },
          {
            name: 'roleId',
            label: 'Assign To Roles',
            controlType: 'MultiSelect',
            lookupEndpoint: '/roles',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'chartConfigurationId',
            label: 'Charts',
            controlType: 'MultiSelect',
            lookupEndpoint: '/chart-all',
            lookupValueField: 'id',
            lookupTextField: 'displayName'
          },
          {
            name: 'kpiId',
            label: 'KPI Cards',
            controlType: 'MultiSelect',
            lookupEndpoint: '/kpi',
            lookupValueField: 'id',
            lookupTextField: 'displayName'
          },
          {
            name: 'notificationId',
            label: 'Notifications',
            controlType: 'MultiSelect',
            lookupEndpoint: '/notifications',
            lookupValueField: 'id',
            lookupTextField: 'notificationTitle'
          },
          {
            name: 'linkId',
            label: 'Quick Links',
            controlType: 'MultiSelect',
            lookupEndpoint: '/links',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'kpiGridIds',
            label: 'KPIs Grid',
            controlType: 'MultiSelect',
            lookupEndpoint: '/kpi',
            lookupValueField: 'id',
            lookupTextField: 'displayName'
          },
          {
            name: 'notificationGridIds',
            label: 'Notifications Grid',
            controlType: 'MultiSelect',
            lookupEndpoint: '/notifications',
            lookupValueField: 'id',
            lookupTextField: 'notificationTitle'
          },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'Kpi',
    title: 'KPIs',
    subtitle: 'Configure key performance indicator goals, thresholds, and queries',
    listRoute: '/Kpi/KpiList',
    detailsRoute: '/Kpi/KpiDetails',
    listEndpoint: '/kpis',
    listMethod: 'POST',
    getByIdEndpoint: '/kpi/{id}',
    createEndpoint: '/kpi',
    updateEndpoint: '/kpi',
    deleteEndpoint: '/kpi/{id}',
    columns: [
      { key: 'displayName', title: 'Name' },
      { key: 'kpiTitle', title: 'Title' },
      { key: 'kpiQuery', title: 'Dynamic Query' },
      { key: 'linkedReportName', title: 'Report' },
      { key: 'linkedFormName', title: 'Form' },
      { key: 'goalValue', title: 'Goal' },
      { key: 'threshold', title: 'Threshold' }
    ],
    searchFields: [{ name: 'displayName', label: 'KPI Name', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'KPI Configuration',
        fields: [
          { name: 'displayName', label: 'Name', controlType: 'Nvarchar', required: true },
          { name: 'kpiTitle', label: 'KPI Title', controlType: 'Nvarchar', required: true },
          { name: 'goalValue', label: 'Goal Value', controlType: 'Int', required: true },
          { name: 'threshold', label: 'Threshold', controlType: 'Int', required: true },
          {
            name: 'predefinedQueryId',
            label: 'Dynamic Query',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'linkedReportId',
            label: 'Linked Report',
            controlType: 'DropDown',
            lookupEndpoint: '/reports',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'linkedFormId',
            label: 'Linked Form',
            controlType: 'DropDown',
            lookupEndpoint: '/form-permissions',
            lookupValueField: 'id',
            lookupTextField: 'name'
          }
        ]
      }
    ]
  },
  {
    key: 'Chart',
    title: 'Chart Configurations',
    subtitle: 'Visual analytics charts connected to predefined SQL queries',
    listRoute: '/Chart/ChartList',
    detailsRoute: '/Chart/ChartDetails',
    listEndpoint: '/chart-configurations',
    listMethod: 'POST',
    getByIdEndpoint: '/chart-configurations/{id}',
    createEndpoint: '/chart-configuration',
    updateEndpoint: '/chart-configurations',
    deleteEndpoint: '/chart-configurations/{id}',
    columns: [
      { key: 'displayName', title: 'Chart Name' },
      { key: 'chartName', title: 'Chart Type' },
      { key: 'queryName', title: 'Query' }
    ],
    searchFields: [{ name: 'displayName', label: 'Chart Name', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Chart Definition',
        fields: [
          { name: 'displayName', label: 'Chart Name', controlType: 'Nvarchar', required: true },
          {
            name: 'queryId',
            label: 'Dynamic Query',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'chartId',
            label: 'Chart Type',
            controlType: 'DropDown',
            required: true,
            options: [
              { value: 1, label: 'Bar' },
              { value: 2, label: 'Column' },
              { value: 3, label: 'Line' },
              { value: 4, label: 'Area' },
              { value: 5, label: 'Pie' },
              { value: 6, label: 'Donut' }
            ]
          },
          { name: 'categoryField', label: 'Category Field', controlType: 'Nvarchar' },
          { name: 'valueField', label: 'Value Field', controlType: 'Nvarchar' },
          { name: 'seriesField', label: 'Series Field', controlType: 'Nvarchar' },
          { name: 'xAxisTitle', label: 'X-Axis Title', controlType: 'Nvarchar' },
          { name: 'yAxisTitle', label: 'Y-Axis Title', controlType: 'Nvarchar' },
          { name: 'showLegend', label: 'Show Legend', controlType: 'Switches' },
          { name: 'isStacked', label: 'Stacked Series', controlType: 'Switches' },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ],
    transformSavePayload: (vals, isEdit) => {
      if (isEdit) return vals;
      return {
        configuration: vals,
        selectedFields: vals.selectedFields || []
      };
    }
  },
  {
    key: 'Document',
    title: 'Documents',
    subtitle: 'Manage shared portal documents and attachments',
    listRoute: '/Document/DocumentList',
    detailsRoute: '/Document/DocumentDetails',
    listEndpoint: '/documents',
    listMethod: 'POST',
    getByIdEndpoint: '/documents/{id}',
    createEndpoint: '/document',
    updateEndpoint: '/documents',
    deleteEndpoint: '/documents/{id}',
    columns: [
      { key: 'name', title: 'Document Name' },
      { key: 'fileName', title: 'File Name' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Document Details',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          { name: 'description', label: 'Description', controlType: 'Nvarchar' }
        ]
      }
    ]
  },
  {
    key: 'EmailTemplate',
    title: 'Email Templates',
    subtitle: 'Manage reusable HTML email notification templates',
    listRoute: '/EmailTemplate/EmailTemplateList',
    detailsRoute: '/EmailTemplate/EmailTemplateDetails',
    listEndpoint: '/email-templates',
    listMethod: 'POST',
    getByIdEndpoint: '/email-templates/{id}',
    createEndpoint: '/email-template',
    updateEndpoint: '/email-templates',
    deleteEndpoint: '/email-templates/{id}',
    columns: [
      { key: 'name', title: 'Template Name' },
      { key: 'description', title: 'Description' }
    ],
    searchFields: [{ name: 'name', label: 'Name', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Email Template',
        fields: [
          { name: 'name', label: 'Template Name', controlType: 'Nvarchar', required: true },
          { name: 'description', label: 'Description', controlType: 'Nvarchar' },
          {
            name: 'headerTableId',
            label: 'Header Entity Table',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'headerQueryId',
            label: 'Header Query',
            controlType: 'DropDown',
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'body', label: 'Template Body', controlType: 'Richtexteditor', required: true, colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'EmailLogs',
    title: 'Email Logs',
    subtitle: 'Inspect outbound system email delivery logs',
    listRoute: '/EmailLogs/EmailLogsList',
    listEndpoint: '/emaillogs',
    listMethod: 'POST',
    canAdd: false,
    canEdit: false,
    columns: [
      { key: 'emailTo', title: 'To' },
      { key: 'subject', title: 'Subject' },
      { key: 'status', title: 'Status' },
      { key: 'sentAt', title: 'Sent At' },
      { key: 'errorMessage', title: 'Error' }
    ]
  },
  {
    key: 'SequenceFormat',
    title: 'Sequence Formats',
    subtitle: 'Auto-numbering sequence prefixes, counters, and padding formats',
    listRoute: '/SequenceFormat/SequenceFormatList',
    detailsRoute: '/SequenceFormat/SequenceFormatDetails',
    listEndpoint: '/sequence-formats',
    listMethod: 'POST',
    getByIdEndpoint: '/sequence-formats/{id}',
    createEndpoint: '/sequence-format',
    updateEndpoint: '/sequence-formats',
    deleteEndpoint: '/sequence-formats/{id}',
    columns: [
      { key: 'sequenceName', title: 'Name' },
      { key: 'sequenceType', title: 'Type', render: (v) => (Number(v) === 2 ? 'Number' : 'Text') },
      { key: 'startValue', title: 'Start Value' },
      { key: 'sequentialCounter', title: 'Counter' },
      { key: 'formatPrefix', title: 'Prefix' },
      { key: 'formatSuffix', title: 'Suffix' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Sequence Format',
        fields: [
          { name: 'sequenceName', label: 'Sequence Name', controlType: 'Nvarchar', required: true },
          { name: 'sequenceType', label: 'Sequence Type', controlType: 'Int' },
          { name: 'formatPrefix', label: 'Format Prefix', controlType: 'Nvarchar' },
          { name: 'formatSuffix', label: 'Format Suffix', controlType: 'Nvarchar' },
          { name: 'startValue', label: 'Start Value', controlType: 'Int' },
          { name: 'sequentialCounter', label: 'Sequential Counter', controlType: 'Int' },
          { name: 'paddingCharacter', label: 'Padding Character', controlType: 'Nvarchar' },
          { name: 'paddingCharacterLength', label: 'Padding Length', controlType: 'Int' },
          { name: 'addYearPrefix', label: 'Add Year Prefix', controlType: 'Switches' },
          { name: 'resetWhenYearChanges', label: 'Reset on New Year', controlType: 'Switches' }
        ]
      }
    ]
  },
  {
    key: 'ResourceString',
    title: 'Resource Strings',
    subtitle: 'Manage localized UI strings and multi-language translations',
    listRoute: '/ResourceString/ResourceStringList',
    detailsRoute: '/ResourceString/ResourceStringDetails',
    listEndpoint: '/resource-strings?languageId=1',
    listMethod: 'POST',
    getByIdEndpoint: '/resource-strings/{id}',
    createEndpoint: '/resource-string',
    updateEndpoint: '/resource-strings',
    deleteEndpoint: '/resource-strings/{id}',
    columns: [
      { key: 'resourceTypeName', title: 'Type' },
      { key: 'resourcestring', title: 'Resource Key' },
      { key: 'translation', title: 'Translation' }
    ],
    searchFields: [{ name: 'resourcestring', label: 'Key', controlType: 'Nvarchar' }],
    formSections: [
      {
        id: 'main',
        title: 'Resource String',
        fields: [
          { name: 'resourcestring', label: 'Resource Key', controlType: 'Nvarchar', required: true },
          { name: 'translation', label: 'Translation Value', controlType: 'Nvarchar', required: true },
          {
            name: 'languageId',
            label: 'Language',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/resource-strings/languages',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'resourceTypeId',
            label: 'Resource Type',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/resource-string-types',
            lookupValueField: 'id',
            lookupTextField: 'name'
          }
        ]
      }
    ]
  },
  {
    key: 'ReportCategory',
    title: 'Report Categories',
    subtitle: 'Organize reports into hierarchical folders and categories',
    listRoute: '/ReportCategory/ReportCategoryList',
    detailsRoute: '/ReportCategory/ReportCategoryDetails',
    listEndpoint: '/report-categories',
    listMethod: 'GET',
    getByIdEndpoint: '/report-categories/{id}',
    createEndpoint: '/report-category',
    updateEndpoint: '/report-categories',
    deleteEndpoint: '/report-categories/{id}',
    columns: [
      { key: 'name', title: 'Category Name' },
      { key: 'description', title: 'Description' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Report Category',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          {
            name: 'parentId',
            label: 'Parent Category',
            controlType: 'DropDown',
            lookupEndpoint: '/report-categories',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'Report',
    title: 'Reports',
    subtitle: 'Configure custom reports and role access permissions',
    listRoute: '/Report/ReportList',
    detailsRoute: '/Report/ReportDetails',
    listEndpoint: '/reports',
    listMethod: 'POST',
    getByIdEndpoint: '/reports/{id}',
    createEndpoint: '/report',
    updateEndpoint: '/reports',
    deleteEndpoint: '/reports/{id}',
    columns: [
      { key: 'name', title: 'Name' },
      { key: 'fileName', title: 'File' },
      { key: 'categoryName', title: 'Category' },
      { key: 'reportType', title: 'Type', render: (v) => (Number(v) === 2 ? 'Barcode' : 'Standard') }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Report Configuration',
        fields: [
          { name: 'name', label: 'Report Name', controlType: 'Nvarchar', required: true },
          {
            name: 'reportCategoryId',
            label: 'Report Category',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/report-categories',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'roleIdList',
            label: 'Authorized Roles',
            controlType: 'MultiSelect',
            lookupEndpoint: '/roles',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'ExcelReportConfig',
    title: 'Excel Report Config',
    subtitle: 'Define structured Excel export templates powered by predefined queries',
    listRoute: '/ExcelReportConfig/ExcelReportConfigList',
    detailsRoute: '/ExcelReportConfig/ExcelReportConfigDetails',
    listEndpoint: '/excel-report-configurations',
    listMethod: 'GET',
    getByIdEndpoint: '/excel-report-configurations/{id}',
    createEndpoint: '/excel-report-configuration',
    updateEndpoint: '/excel-report-configurations',
    deleteEndpoint: '/excel-report-configurations/{id}',
    columns: [
      { key: 'reportName', title: 'Report Name' },
      { key: 'headerQueryName', title: 'Header Query' },
      { key: 'description', title: 'Description' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Excel Report Config',
        fields: [
          { name: 'reportName', label: 'Report Name', controlType: 'Nvarchar', required: true },
          {
            name: 'headerQueryId',
            label: 'Header Query',
            controlType: 'DropDown',
            required: true,
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'PdfReportConfiguration',
    title: 'PDF Report Configuration',
    subtitle: 'Configure fillable PDF report templates and query mappings',
    listRoute: '/PdfReportConfiguration/PdfReportConfigurationList',
    detailsRoute: '/PdfReportConfiguration/PdfReportConfigurationDetails',
    listEndpoint: '/pdf-report-configurations/pdfmapping',
    listMethod: 'POST',
    getByIdEndpoint: '/pdf-report-configurations/{id}',
    createEndpoint: '/pdf-report-configurations',
    updateEndpoint: '/pdf-report-configurations',
    deleteEndpoint: '/pdf-report-configurations/{id}',
    columns: [
      { key: 'name', title: 'Report Name' },
      { key: 'uploadReportPath', title: 'Template File' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'PDF Report Config',
        fields: [
          { name: 'name', label: 'Report Name', controlType: 'Nvarchar', required: true },
          {
            name: 'queryId',
            label: 'Header Query',
            controlType: 'DropDown',
            lookupEndpoint: '/predefined-queries/pdf-report-configurations',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'detailQueryId',
            label: 'Detail Query',
            controlType: 'DropDown',
            lookupEndpoint: '/predefined-queries',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          {
            name: 'entityId',
            label: 'Entity Table',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'maxDetailRecordsFirstPage', label: 'First Page Max Rows', controlType: 'Int' },
          { name: 'continuationPageDetailCount', label: 'Continuation Page Rows', controlType: 'Int' }
        ]
      }
    ]
  },
  {
    key: 'PredefinedQuery',
    title: 'Predefined Queries',
    subtitle: 'SQL query library with parameters and live test execution',
    listRoute: '/PredefinedQuery/PredefinedQueryList',
    detailsRoute: '/PredefinedQuery/PredefinedQueryDetails',
    listEndpoint: '/predefined-queries',
    listMethod: 'POST',
    getByIdEndpoint: '/predefined-queries/{id}',
    createEndpoint: '/predefined-query',
    updateEndpoint: '/predefined-queries',
    deleteEndpoint: '/predefined-queries/{id}',
    columns: [
      { key: 'name', title: 'Query Name' },
      { key: 'queryTypeName', title: 'Type' },
      { key: 'dynamicQuery', title: 'Dynamic Query' }
    ],
    searchFields: [{ name: 'name', label: 'Query Name', controlType: 'Nvarchar' }]
  },
  {
    key: 'ImportProfile',
    title: 'Import Profiles',
    subtitle: 'Excel/CSV bulk import mapping profiles, template export, and execution logs',
    listRoute: '/ImportProfile/ImportProfileList',
    detailsRoute: '/ImportProfile/ImportProfileDetails',
    listEndpoint: '/tables/0/import-profiles',
    listMethod: 'GET',
    getByIdEndpoint: '/tables/import-profiles/{id}',
    createEndpoint: '/tables/import-profiles',
    updateEndpoint: '/tables/import-profiles',
    deleteEndpoint: '/tables/import-profiles/{id}',
    columns: [{ key: 'name', title: 'Profile Name' }]
  },
  {
    key: 'FileIntegration',
    title: 'File Integration',
    subtitle: 'Scheduled SFTP and shared-folder CSV/Excel import-export jobs',
    listRoute: '/FileIntegration/FileIntegrationList',
    detailsRoute: '/FileIntegration/FileIntegrationDetails',
    listEndpoint: '/integrations/files/header-configurations',
    listMethod: 'POST',
    getByIdEndpoint: '/integrations/files/header-configurations/{id}',
    createEndpoint: '/integrations/files/header-configuration',
    updateEndpoint: '/integrations/files/header-configurations',
    deleteEndpoint: '/integrations/files/header-configurations/{id}',
    columns: [{ key: 'name', title: 'Name' }],
    formSections: [
      {
        id: 'main',
        title: 'File Integration Setup',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          {
            name: 'entity',
            label: 'Entity Table',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'fileName', label: 'File Name Pattern', controlType: 'Nvarchar' },
          { name: 'sftpHostName', label: 'SFTP Host', controlType: 'Nvarchar' },
          { name: 'sftpFolder', label: 'SFTP Folder', controlType: 'Nvarchar' },
          { name: 'networkFolder', label: 'Network Folder', controlType: 'Nvarchar' },
          { name: 'delimiterCharacter', label: 'Delimiter', controlType: 'Nvarchar' },
          { name: 'taskEnabled', label: 'Task Enabled', controlType: 'Switches' },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'XmlIntegrations',
    title: 'XML Integration',
    subtitle: 'XML/SFTP scheduled import & export pipelines',
    listRoute: '/XmlIntegrations/XmlIntegrationsList',
    detailsRoute: '/XmlIntegrations/XmlIntegrationsDetails',
    listEndpoint: '/integrations/xml/header-configurations',
    listMethod: 'POST',
    getByIdEndpoint: '/integrations/xml/header-configurations/{id}',
    createEndpoint: '/integrations/xml/header-configuration',
    deleteEndpoint: '/integrations/xml/header-configurations/{id}',
    columns: [{ key: 'name', title: 'Name' }],
    formSections: [
      {
        id: 'main',
        title: 'XML Integration Setup',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          {
            name: 'headerEntity',
            label: 'Header Entity',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'fileName', label: 'File Name', controlType: 'Nvarchar' },
          { name: 'ftpHostName', label: 'FTP/SFTP Host', controlType: 'Nvarchar' },
          { name: 'sftpFolder', label: 'SFTP Folder', controlType: 'Nvarchar' },
          { name: 'networkFolder', label: 'Network Folder', controlType: 'Nvarchar' },
          { name: 'taskEnabled', label: 'Task Enabled', controlType: 'Switches' },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'RestPullIntegration',
    title: 'REST Pull Integration',
    subtitle: 'Inbound REST API polling connectors & JSON field mapping',
    listRoute: '/RestPullIntegration/RestPullIntegrationList',
    detailsRoute: '/RestPullIntegration/RestPullIntegrationDetails',
    listEndpoint: '/integrations/rest-pull/header-configurations',
    listMethod: 'POST',
    getByIdEndpoint: '/integrations/rest-pull/header-configurations/{id}',
    createEndpoint: '/integrations/rest-pull/header-configuration',
    updateEndpoint: '/integrations/rest-pull/header-configurations',
    deleteEndpoint: '/integrations/rest-pull/header-configurations/{id}',
    columns: [{ key: 'name', title: 'Name' }],
    formSections: [
      {
        id: 'main',
        title: 'REST Pull Configuration',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          { name: 'apiurl', label: 'API URL', controlType: 'Hyperlink', required: true },
          { name: 'apiUrlverb', label: 'HTTP Method (GET/POST)', controlType: 'Nvarchar' },
          {
            name: 'entity',
            label: 'Target Entity',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'recurrenceRule', label: 'Recurrence Rule', controlType: 'Nvarchar' },
          { name: 'taskEnabled', label: 'Task Enabled', controlType: 'Switches' },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'RestPushIntegration',
    title: 'REST Push Integration',
    subtitle: 'Outbound webhook & REST push API connectors',
    listRoute: '/RestPushIntegration/RestPushIntegrationList',
    detailsRoute: '/RestPushIntegration/RestPushIntegrationDetails',
    listEndpoint: '/integrations/rest-push/header-configurations',
    listMethod: 'POST',
    getByIdEndpoint: '/integrations/rest-push/header-configurations/{id}',
    createEndpoint: '/integrations/rest-push/header-configuration',
    updateEndpoint: '/integrations/rest-push/header-configurations',
    deleteEndpoint: '/integrations/rest-push/header-configurations/{id}',
    columns: [{ key: 'name', title: 'Name' }],
    formSections: [
      {
        id: 'main',
        title: 'REST Push Configuration',
        fields: [
          { name: 'name', label: 'Name', controlType: 'Nvarchar', required: true },
          { name: 'apiurl', label: 'API URL', controlType: 'Hyperlink', required: true },
          { name: 'apiUrlverb', label: 'HTTP Method (POST/PUT)', controlType: 'Nvarchar' },
          {
            name: 'entity',
            label: 'Source Entity',
            controlType: 'DropDown',
            lookupEndpoint: '/tables',
            lookupValueField: 'id',
            lookupTextField: 'name'
          },
          { name: 'requestJsonTemplate', label: 'JSON Payload Template', controlType: 'Richtexteditor', colSpan: 12 },
          { name: 'taskEnabled', label: 'Task Enabled', controlType: 'Switches' },
          { name: 'description', label: 'Description', controlType: 'Richtexteditor', colSpan: 12 }
        ]
      }
    ]
  },
  {
    key: 'SSOConfiguration',
    title: 'SSO Configuration',
    subtitle: 'Configure SAML 2.0 Identity Providers and certificates',
    listRoute: '/SSOConfiguration/SSOConfigurationList',
    detailsRoute: '/SSOConfiguration/SSOConfigurationDetails',
    listEndpoint: '/ssoconfigurations',
    listMethod: 'POST',
    getByIdEndpoint: '/ssoconfiguration/{id}',
    createEndpoint: '/ssoconfigurations',
    updateEndpoint: '/ssoconfiguration/{id}',
    deleteEndpoint: '/ssoconfiguration/{id}',
    columns: [
      { key: 'name', title: 'Name' },
      { key: 'idpUrl', title: 'IdP URL' },
      { key: 'ssoServiceUrl', title: 'SSO Service URL' },
      { key: 'isEnable', title: 'Enabled' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'SAML Identity Provider',
        fields: [
          { name: 'name', label: 'Provider Name', controlType: 'Nvarchar', required: true },
          { name: 'idpUrl', label: 'IdP URL', controlType: 'Hyperlink', required: true },
          { name: 'ssoServiceUrl', label: 'SSO Service URL', controlType: 'Hyperlink', required: true },
          { name: 'isEnable', label: 'Enable Provider', controlType: 'Switches' },
          { name: 'isSignAuthRequest', label: 'Sign Auth Request', controlType: 'Switches' },
          { name: 'isSignLogoutRequest', label: 'Sign Logout Request', controlType: 'Switches' },
          { name: 'wantAssertionSigned', label: 'Want Assertion Signed', controlType: 'Switches' },
          { name: 'wantAssertionEncrypted', label: 'Want Assertion Encrypted', controlType: 'Switches' }
        ]
      }
    ]
  },
  {
    key: 'SSOSettings',
    title: 'SSO Settings',
    subtitle: 'Global SAML certificate store and SSO enforcement settings',
    listRoute: '/SSOSettings/SSOSettingsList',
    detailsRoute: '/SSOSettings/SSOSettingsDetails',
    listEndpoint: '/ssosettings',
    listMethod: 'POST',
    getByIdEndpoint: '/ssosetting/{id}',
    createEndpoint: '/ssosettings',
    updateEndpoint: '/ssosetting/{id}',
    columns: [
      { key: 'certificateStoreLocation', title: 'Certificate Store' },
      { key: 'certificateThumbprint', title: 'Thumbprint' },
      { key: 'applySingleSignOnForAllUsers', title: 'Enforce SSO' },
      { key: 'allowCustomUrlLogin', title: 'Allow Custom Login' }
    ],
    formSections: [
      {
        id: 'main',
        title: 'Global SSO Setting',
        fields: [
          { name: 'certificateStoreLocation', label: 'Certificate Store Location', controlType: 'Nvarchar' },
          { name: 'certificateThumbprint', label: 'Certificate Thumbprint', controlType: 'Nvarchar' },
          { name: 'applySingleSignOnForAllUsers', label: 'Apply SSO For All Users', controlType: 'Switches' },
          { name: 'allowCustomUrlLogin', label: 'Allow Custom URL Login', controlType: 'Switches' },
          { name: 'password', label: 'Certificate Password', controlType: 'Nvarchar' }
        ]
      }
    ]
  },
  {
    key: 'AuditLog',
    title: 'Audit Logs',
    subtitle: 'Full field-level change history across portal entities',
    listRoute: '/AuditLog/AuditLogList',
    listEndpoint: '/audit-logs',
    listMethod: 'GET',
    canAdd: false,
    canEdit: false,
    columns: [
      { key: 'tableName', title: 'Table' },
      { key: 'action', title: 'Action' },
      { key: 'fieldName', title: 'Field' },
      { key: 'changedBy', title: 'Changed By' },
      { key: 'changedDate', title: 'Date' }
    ]
  }
];
