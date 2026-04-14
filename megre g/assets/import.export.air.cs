<style>
        /* Modern Design Styles */
        :root {
            --primary-color: #007BFF; /* A professional blue */
            --primary-light: #e6f2ff;
            --background-color: #f8f9fa;
            --container-bg: #ffffff;
            --text-color: #495057;
            --label-color: #6c757d;
            --border-color: #ced4da;
            --border-focus-color: #80bdff;
            --shadow-color: rgba(0, 0, 0, 0.1);
        }

        body {
            font-family: 'Poppins', sans-serif;
            background-color: var(--background-color);
            color: var(--text-color);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 40px 20px;
            min-height: 100vh;
            box-sizing: border-box;
        }

        .form-container {
            background-color: var(--container-bg);
            padding: 40px;
            border-radius: 12px;
            box-shadow: 0 10px 25px var(--shadow-color);
            width: 100%;
            max-width: 850px;
        }

        .form-header {
            text-align: center;
            margin-bottom: 40px;
        }
        .form-header .step {
            color: var(--primary-color);
            font-size: 1.1em;
            font-weight: 600;
        }
        .form-header .title {
            font-size: 2em;
            font-weight: 600;
            color: #343a40;
            margin-top: 5px;
        }

        .form-section {
            margin-bottom: 30px;
            border-bottom: 1px solid #e9ecef;
            padding-bottom: 25px;
        }
        .section-title {
            font-size: 1.25em;
            font-weight: 600;
            color: var(--text-color);
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        

        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 25px;
        }

        .form-group {
            display: flex;
            flex-direction: column;
        }
        .fa{
            margin-left: 5px;
        }



        .form-group label {
            margin-bottom: 8px;
            font-size: 1em;
            font-weight: 500;
            color: var(--label-color);
        }
        .form-group input[type="text"],
        .form-group input[type="number"],
        .form-group select {
            padding: 12px 15px;
            border: 1px solid var(--border-color);
            border-radius: 8px;
            font-size: 1em;
            font-family: 'Poppins', sans-serif;
            width: 100%;
            box-sizing: border-box;
            transition: border-color 0.2s, box-shadow 0.2s;
        }
        .form-group input[type="text"]::placeholder,
        .form-group input[type="number"]::placeholder,
        .form-group select {
            color: #aaa;
        }
        .form-group input[type="text"]:focus,
        .form-group input[type="number"]:focus,
        .form-group select:focus {
            outline: none;
            border-color: var(--border-focus-color);
            box-shadow: 0 0 0 3px rgba(0, 123, 255, 0.25);
        }

        /* Custom Radio Buttons */
        .terms-group {
            display: flex;
            align-items: center;
            gap: 20px;
            padding-top: 5px;
        }
        .terms-group label {
            display: flex;
            align-items: center;
            cursor: pointer;
            font-weight: 400;
        }
        .terms-group input[type="radio"] {
            display: none;
        }
        .terms-group label::before {
            content: '';
            width: 18px;
            height: 18px;
            border-radius: 50%;
            border: 2px solid var(--border-color);
            margin-right: 8px;
            transition: all 0.2s;
        }
        .terms-group input[type="radio"]:checked + label::before {
            background-color: var(--primary-color);
            border-color: var(--primary-color);
            box-shadow: inset 0 0 0 3px white;
        }

        /* Custom Checkbox */
        .haze-cargo-group {
            display: flex;
            align-items: center;
            cursor: pointer;
            margin-top: 10px;
        }
         .haze-cargo-group label {
            font-weight: 400;
        }
        .haze-cargo-group input[type="checkbox"] {
            display: none;
        }
        .haze-cargo-group label::before {
            content: '\2713'; /* Checkmark character */
            display: inline-block;
            width: 18px;
            height: 18px;
            border: 2px solid var(--border-color);
            border-radius: 4px;
            margin-right: 10px;
            text-align: center;
            line-height: 18px;
            font-size: 14px;
            color: transparent;
            transition: all 0.2s;
        }
        .haze-cargo-group input[type="checkbox"]:checked + label::before {
            background-color: var(--primary-color);
            border-color: var(--primary-color);
            color: white;
        }
        
        /* New Styles for Dimension Inputs */
        .dimension-inputs {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .dimension-inputs span {
            font-size: 1.2em;
            color: var(--label-color);
        }
        .dimension-inputs select {
            width: 90px;
            flex-shrink: 0;
        }
        .form-grid .span-full {
            grid-column: 1 / -1;
        }

        .btn-container {
            text-align: center;
            margin-top: 40px;
        }
        .next-btn {
            background-color: var(--primary-color);
            color: white;
            padding: 15px 40px;
            border: none;
            border-radius: 8px;
            font-size: 1.1em;
            font-weight: 600;
            font-family: 'Poppins', sans-serif;
            cursor: pointer;
            transition: background-color 0.3s, transform 0.2s, box-shadow 0.2s;
        }
        .next-btn:hover {
            background-color: #0056b3;
            box-shadow: 0 4px 15px rgba(0, 123, 255, 0.3);
            transform: translateY(-3px);
        }
    </style>